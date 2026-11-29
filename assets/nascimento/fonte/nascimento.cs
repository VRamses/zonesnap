// nascimento.exe <processo> <largura> <altura> <log> [gancho] [diag]
//
// Faz a janela principal do jogo nascer com o cliente no tamanho cheio, para o
// dispositivo grafico do jogo ser criado ja na medida certa.
//
// Caminho principal (com "gancho"): instala o gancho CBT da
// nascimento-hook.dll nas threads do jogo. O gancho roda dentro do
// CreateWindowEx do proprio jogo e aumenta o tamanho pedido pelo tamanho da
// moldura, entao o cliente nasce cheio. Nao ha corrida: quando o jogo pergunta
// o tamanho do cliente, ele ja e o tamanho cheio.
//
// Este ajudante so observa e escreve no log. Quem tira a legenda depois e o
// janelas.ahk, no evento de nascimento, como sempre fez.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public class Nascimento
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    public struct MSG
    {
        public IntPtr hwnd; public uint message; public IntPtr wParam; public IntPtr lParam;
        public uint time; public int x; public int y;
    }

    private delegate bool EnumProc(IntPtr h, IntPtr l);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate IntPtr DelInstalar(uint threadId);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate bool DelRemover(IntPtr gancho);

    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLongW(IntPtr h, int idx);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr(IntPtr h, int idx);
    [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr h, uint cmd);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr h, out RECT r);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassNameW(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] private static extern bool PeekMessage(out MSG m, IntPtr h, uint min, uint max, uint remove);
    [DllImport("user32.dll")] private static extern bool TranslateMessage(ref MSG m);
    [DllImport("user32.dll")] private static extern IntPtr DispatchMessage(ref MSG m);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] private static extern IntPtr LoadLibraryW(string caminho);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)] private static extern IntPtr GetProcAddress(IntPtr modulo, string nome);

    private const long WS_CAPTION = 0x00C00000L;
    private const long WS_EX_TOOLWINDOW = 0x00000080L;
    private const uint GW_OWNER = 4;

    private static string log = "";
    private static string nome = "";
    private static uint alvo = 0;
    private static int largura = 0;
    private static int altura = 0;
    private static bool diag = false;
    private static bool modoGancho = false;
    private static bool anunciouProcesso = false;
    private static bool anunciouGancho = false;
    private static bool erroNoLacoLogado = false;
    private static long instalacoes = 0;
    private static DateTime inicioDoProcesso = DateTime.MinValue;
    private static DateTime nascimentoVisto = DateTime.MinValue;
    private static HashSet<long> vistos = new HashSet<long>();
    private static Dictionary<uint, bool> comGancho = new Dictionary<uint, bool>();
    private static Dictionary<uint, int> tentativasGancho = new Dictionary<uint, int>();
    private static DateTime proximaInstalacao = DateTime.MinValue;

    private static IntPtr dll = IntPtr.Zero;
    private static DelInstalar instalar = null;
    private static DelRemover remover = null;
    private static List<IntPtr> ganchos = new List<IntPtr>();
    private static IntPtr candidata = IntPtr.Zero;
    private static string detalheCandidata = "";
    private static string ultimoTamanho = "";

    public static int Main(string[] args)
    {
        if (args.Length < 4)
        {
            Console.Error.WriteLine("uso: nascimento.exe <processo> <largura> <altura> <log> [gancho] [diag]");
            return 2;
        }
        nome = args[0];
        largura = int.Parse(args[1]);
        altura = int.Parse(args[2]);
        log = args[3];
        for (int i = 4; i < args.Length; i++)
        {
            if (string.Equals(args[i], "gancho", StringComparison.OrdinalIgnoreCase)) modoGancho = true;
            if (string.Equals(args[i], "diag", StringComparison.OrdinalIgnoreCase)) diag = true;
        }
        string curto = args[0];

        Stopwatch relogio = Stopwatch.StartNew();
        long varreduras = 0;

        while (relogio.Elapsed.TotalSeconds < 300)
        {
            try
            {
                MSG m;
                while (PeekMessage(out m, IntPtr.Zero, 0, 0, 1))
                {
                    TranslateMessage(ref m);
                    DispatchMessage(ref m);
                }

                if (alvo == 0)
                {
                    Process[] ps = Process.GetProcessesByName(curto);
                    if (ps.Length > 0)
                    {
                        try { inicioDoProcesso = ps[0].StartTime; } catch { inicioDoProcesso = DateTime.MinValue; }
                        alvo = (uint)ps[0].Id;
                        if (!anunciouProcesso)
                        {
                            anunciouProcesso = true;
                            Anotar("nascimento: processo visto (pid " + alvo + ") em " + relogio.ElapsedMilliseconds + " ms de ajudante");
                        }
                    }
                }

                if (alvo == 0)
                    continue;

                if (modoGancho && DateTime.Now >= proximaInstalacao)
                {
                    proximaInstalacao = DateTime.Now.AddMilliseconds(50);
                    InstalarGanchos();
                }

                candidata = IntPtr.Zero;
                EnumWindows(Procurar, IntPtr.Zero);
                varreduras++;

                if (candidata != IntPtr.Zero)
                {
                    long desde = DesdeProcesso();
                    string comGanchoTexto = modoGancho ? ", gancho em " + instalacoes + " thread(s)" : ", sem gancho";
                    if (nascimentoVisto == DateTime.MinValue)
                    {
                        nascimentoVisto = DateTime.Now;
                        Anotar("nascimento: primeira janela candidata, " + desde + " ms do inicio do processo: "
                            + detalheCandidataTamanho() + comGanchoTexto);
                    }
                    if (detalheCandidata == "cheio")
                    {
                        Anotar("nascimento: cliente cheio em " + desde + " ms do inicio do processo: "
                            + detalheCandidataTamanho() + comGanchoTexto + ", " + varreduras + " varreduras");
                        DesinstalarGanchos();
                        return 0;
                    }
                    if ((DateTime.Now - nascimentoVisto).TotalMilliseconds > 4000)
                    {
                        Anotar("nascimento: o cliente nao chegou ao tamanho cheio: " + detalheCandidataTamanho() + comGanchoTexto);
                        DesinstalarGanchos();
                        return 1;
                    }
                }
            }
            catch (Exception e)
            {
                if (!erroNoLacoLogado)
                {
                    erroNoLacoLogado = true;
                    Anotar("nascimento: erro no laco do ajudante: " + e.GetType().Name + " " + e.Message);
                }
            }
        }

        Anotar("nascimento: ajudante desistiu sem achar a janela de " + curto + " em " + (relogio.ElapsedMilliseconds / 1000) + " s");
        DesinstalarGanchos();
        return 1;
    }

    private static long DesdeProcesso()
    {
        if (inicioDoProcesso == DateTime.MinValue)
            return -1;
        return (long)(DateTime.Now - inicioDoProcesso).TotalMilliseconds;
    }

    private static string detalheCandidataTamanho()
    {
        RECT j, c;
        GetWindowRect(candidata, out j);
        GetClientRect(candidata, out c);
        int w = j.Right - j.Left, h = j.Bottom - j.Top;
        int cw = c.Right - c.Left, ch = c.Bottom - c.Top;
        return "janela " + w + "x" + h + ", cliente " + cw + "x" + ch + ", moldura " + (w - cw) + "x" + (h - ch);
    }

    private static void InstalarGanchos()
    {
        if (dll == IntPtr.Zero)
        {
            string caminho = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "nascimento-hook.dll");
            if (!File.Exists(caminho))
                caminho = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(log)), "nascimento-hook.dll");
            dll = LoadLibraryW(caminho);
            if (dll == IntPtr.Zero)
            {
                Anotar("nascimento: nao carregou " + caminho + " (erro " + Marshal.GetLastWin32Error() + "), seguindo so com a varredura");
                modoGancho = false;
                return;
            }
            IntPtr pi = GetProcAddress(dll, "Instalar");
            IntPtr pr = GetProcAddress(dll, "Remover");
            if (pi == IntPtr.Zero)
            {
                Anotar("nascimento: a dll nao exporta Instalar, seguindo so com a varredura");
                modoGancho = false;
                return;
            }
            instalar = (DelInstalar)Marshal.GetDelegateForFunctionPointer(pi, typeof(DelInstalar));
            if (pr != IntPtr.Zero)
                remover = (DelRemover)Marshal.GetDelegateForFunctionPointer(pr, typeof(DelRemover));

        }

        Process p;
        try { p = Process.GetProcessById((int)alvo); }
        catch { return; }

        ProcessThreadCollection threads;
        try { threads = p.Threads; }
        catch { return; }

        bool instalou = false;
        foreach (ProcessThread t in threads)
        {
            uint tid;
            try { tid = (uint)t.Id; }
            catch { continue; }

            if (comGancho.ContainsKey(tid))
                continue;

            int tentativas;
            tentativasGancho.TryGetValue(tid, out tentativas);
            if (tentativas >= 3)
                continue;
            tentativasGancho[tid] = tentativas + 1;

            IntPtr h;
            try { h = instalar(tid); }
            catch { h = IntPtr.Zero; }

            if (h != IntPtr.Zero)
            {
                ganchos.Add(h);
                comGancho[tid] = true;
                instalacoes++;
                instalou = true;
            }
        }
        if (instalou && !anunciouGancho)
        {
            anunciouGancho = true;
            Anotar("nascimento: gancho cbt instalado (" + instalacoes + " thread(s))");
        }
    }

    private static void DesinstalarGanchos()
    {
        if (remover == null)
            return;
        foreach (IntPtr h in ganchos)
            remover(h);
        ganchos.Clear();
    }

    private static long Estilo(IntPtr h)
    {
        if (IntPtr.Size == 8)
            return (long)GetWindowLongPtr(h, -16);
        return (long)GetWindowLongW(h, -16);
    }

    private static bool Procurar(IntPtr h, IntPtr l)
    {
        uint pid;
        GetWindowThreadProcessId(h, out pid);
        if (pid != alvo)
            return true;

        RECT r;
        if (!GetWindowRect(h, out r))
            return true;

        long estilo = Estilo(h);
        long ex = (long)GetWindowLongW(h, -20);
        RECT c;
        GetClientRect(h, out c);
        int cw = c.Right - c.Left, ch = c.Bottom - c.Top;

        if (diag && vistos.Add((long)h))
        {
            StringBuilder sb = new StringBuilder(256);
            GetClassNameW(h, sb, 256);
            Anotar("nascimento: DIAG viu hwnd " + h + " classe '" + sb.ToString() + "' estilo 0x" + estilo.ToString("X")
                + " ex 0x" + ex.ToString("X") + " visivel " + (IsWindowVisible(h) ? 1 : 0)
                + " dono " + GetWindow(h, GW_OWNER)
                + " janela " + (r.Right - r.Left) + "x" + (r.Bottom - r.Top)
                + " cliente " + cw + "x" + ch
                + " desde o inicio do processo " + DesdeProcesso() + " ms");
        }

        if (GetWindow(h, GW_OWNER) != IntPtr.Zero)
            return true;
        if ((ex & WS_EX_TOOLWINDOW) != 0)
            return true;
        if (cw <= 0 || ch <= 0)
            return true;
        if (r.Right - r.Left < largura || r.Bottom - r.Top < altura)
            return true;

        candidata = h;
        detalheCandidata = (cw >= largura && ch >= altura) ? "cheio" : "menor";
        string agora = (r.Right - r.Left) + "x" + (r.Bottom - r.Top) + "/" + cw + "x" + ch;
        if (agora != ultimoTamanho)
        {
            ultimoTamanho = agora;
            Anotar("nascimento: janela " + (r.Right - r.Left) + "x" + (r.Bottom - r.Top)
                + ", cliente " + cw + "x" + ch + " em " + DesdeProcesso() + " ms do inicio do processo");
        }
        return false;
    }

    private static void Anotar(string texto)
    {
        try
        {
            File.AppendAllText(log, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + nome + " " + texto + "\r\n");
        }
        catch { }
    }
}




