// nascimento-hook.dll
//
// Gancho CBT que corrige o tamanho da janela do jogo dentro do proprio
// CreateWindowEx, antes de a janela existir. O jogo pede uma janela de
// "largura x altura" e o sistema desconta a moldura, entregando um cliente
// menor; o dispositivo grafico nasce nesse cliente menor e depois tudo o que
// aparece na tela sai esticado. Aumentando o pedido pelo tamanho da moldura, o
// cliente nasce na medida cheia e o dispositivo nasce certo: nada e esticado
// depois.
//
// Medido: o Windows honra cx/cy alterados no CREATESTRUCT, mas descarta
// alteracoes em style, por isso o caminho aqui e o tamanho, nao a legenda.
//
// Quem instala e o nascimento.exe, que chama Instalar(tid) para cada thread do
// jogo. O gancho e de thread: so roda nas threads daquele processo, por isso
// nao precisa saber de quem e a janela.

#include <windows.h>
#include <stdio.h>
#include <stdlib.h>

static HINSTANCE g_inst;

static void AnotarDll(const char *texto)
{
    char caminho[MAX_PATH];
    DWORD n;
    FILE *f;

    n = GetModuleFileNameA(g_inst, caminho, MAX_PATH);
    if (n == 0 || n >= MAX_PATH)
        return;
    while (n > 0 && caminho[n - 1] != '\\')
        n--;
    caminho[n] = 0;
    lstrcatA(caminho, "nascimento-hook.log");

    if (fopen_s(&f, caminho, "a") != 0 || f == NULL)
        return;
    fprintf(f, "%s\r\n", texto);
    fclose(f);
}

BOOL WINAPI DllMain(HINSTANCE h, DWORD motivo, LPVOID reservado)
{
    if (motivo == DLL_PROCESS_ATTACH) {
        g_inst = h;
        DisableThreadLibraryCalls(h);
    }
    return TRUE;
}

static HWND g_alvo;
static int g_pedidoL;
static int g_pedidoA;

static LRESULT CALLBACK GanchoCbt(int nCode, WPARAM wParam, LPARAM lParam)
{
    if ((nCode == HCBT_SETFOCUS || nCode == HCBT_ACTIVATE) && g_alvo != NULL && (HWND)wParam == g_alvo) {
        HWND h = g_alvo;
        LONG estilo = (LONG)GetWindowLongW(h, GWL_STYLE);
        char linha[256];
        RECT c;
        g_alvo = NULL;
        SetWindowLongW(h, GWL_STYLE, (LONG)(estilo & ~(DWORD)(WS_CAPTION | WS_SYSMENU)));
        SetWindowPos(h, NULL, 0, 0, g_pedidoL, g_pedidoA,
                     SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
        GetClientRect(h, &c);
        wsprintfA(linha, "gancho: no foco, estilo 0x%08lX virou 0x%08lX, cliente %dx%d",
                  (unsigned long)estilo, (unsigned long)GetWindowLongW(h, GWL_STYLE),
                  (int)(c.right - c.left), (int)(c.bottom - c.top));
        AnotarDll(linha);
        return CallNextHookEx(NULL, nCode, wParam, lParam);
    }
    if (nCode == HCBT_CREATEWND) {
        CBT_CREATEWNDW *cbt = (CBT_CREATEWNDW *)lParam;
        if (cbt != NULL && cbt->lpcs != NULL) {
            CREATESTRUCTW *cs = cbt->lpcs;
            int largura = (int)cs->cx;
            int altura = (int)cs->cy;
            if (largura >= 800 && altura >= 500
                && (cs->style & WS_CAPTION) != 0
                && (cs->style & WS_CHILD) == 0
                && cs->hwndParent == NULL
                && (cs->dwExStyle & WS_EX_TOOLWINDOW) == 0) {
                RECT r;
                char linha[256];
                r.left = 0;
                r.top = 0;
                r.right = largura;
                r.bottom = altura;
                if (AdjustWindowRectEx(&r, cs->style, FALSE, cs->dwExStyle)) {
                    cs->cx = r.right - r.left;
                    cs->cy = r.bottom - r.top;
                    wsprintfA(linha, "gancho: pedido %dx%d nasce com %dx%d (cliente cheio), estilo 0x%08lX",
                              largura, altura, (int)cs->cx, (int)cs->cy, (unsigned long)cs->style);
                    AnotarDll(linha);
                    if ((HWND)wParam != NULL && IsWindow((HWND)wParam)) {
                        g_pedidoL = largura;
                        g_pedidoA = altura;
                        g_alvo = (HWND)wParam;
                    }
                }
            }
        }
    }
    return CallNextHookEx(NULL, nCode, wParam, lParam);
}


__declspec(dllexport) HHOOK Instalar(DWORD threadId)
{
    HMODULE mod = NULL;
    HHOOK gancho;

    if (!GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                            (LPCWSTR)(void *)GanchoCbt, &mod))
        return NULL;

    gancho = SetWindowsHookExW(WH_CBT, GanchoCbt, mod, threadId);
    return gancho;
}

__declspec(dllexport) BOOL Remover(HHOOK gancho)
{
    return UnhookWindowsHookEx(gancho);
}




