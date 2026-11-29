//! Nascimento sem moldura.
//!
//! Alguns jogos criam o dispositivo gráfico com o tamanho do cliente que existe
//! no instante em que a janela abre e convertem a posição do mouse por esse
//! tamanho. O Civilization V é o caso conhecido: se a legenda sai depois que a
//! janela já existe, a imagem fica esticada na vertical e o clique desloca na
//! proporção do esticamento (até 29 px embaixo numa zona de 1440).
//!
//! A correção é agir dentro do `CreateWindowEx` do jogo. O `nascimento.exe`
//! injeta a `nascimento-hook.dll` no processo e o gancho `WH_CBT` infla o
//! tamanho pedido pelo tamanho da moldura e, no primeiro foco, tira a legenda e
//! fixa a janela. Quando o `CreateWindowEx` devolve, o cliente já é o da zona,
//! então o jogo mede o tamanho certo e não há esticamento nenhum.
//!
//! Os dois binários são de 32 bits (o Civ V é de 32 bits) e vão embutidos no
//! ZoneSnap, extraídos em `%APPDATA%\ZoneSnap\nascimento` na primeira vez que
//! fazem falta. O ajudante escreve `nascimento.log` e a DLL escreve
//! `nascimento-hook.log` na mesma pasta.

use std::path::{Path, PathBuf};
use std::process::Command;

use windows_sys::Win32::Foundation::CloseHandle;
use windows_sys::Win32::System::ProcessStatus::EnumProcesses;
use windows_sys::Win32::System::Threading::{
    OpenProcess, QueryFullProcessImageNameW, PROCESS_QUERY_LIMITED_INFORMATION,
};

const AJUDANTE: &[u8] = include_bytes!("../assets/nascimento/nascimento.exe");
const GANCHO: &[u8] = include_bytes!("../assets/nascimento/nascimento-hook.dll");

/// Criação sem console: o ajudante é um programa de janela, mas quem chama é o
/// ZoneSnap e ninguém deve ver nada na tela.
const SEM_JANELA: u32 = 0x0800_0000;

/// Pasta de trabalho do ajudante: é onde ele acha a DLL e grava os dois logs.
pub fn pasta() -> Option<PathBuf> {
    let dir = crate::config::config_dir().join("nascimento");
    std::fs::create_dir_all(&dir).ok()?;
    Some(dir)
}

fn versao_confere(dir: &Path) -> bool {
    std::fs::read_to_string(dir.join("versao.txt"))
        .map(|s| s.trim() == env!("CARGO_PKG_VERSION"))
        .unwrap_or(false)
}

fn escrever(caminho: &Path, bytes: &[u8]) -> bool {
    std::fs::write(caminho, bytes).is_ok()
}

/// Extrai o ajudante e a DLL, se ainda não estão lá ou se são de outra versão.
pub fn garantir() -> Option<PathBuf> {
    let dir = pasta()?;
    let exe = dir.join("nascimento.exe");
    let dll = dir.join("nascimento-hook.dll");
    if versao_confere(&dir) && exe.is_file() && dll.is_file() {
        return Some(exe);
    }
    if !escrever(&exe, AJUDANTE) {
        crate::log("nascimento: não consegui escrever o ajudante na pasta de configuração");
        return None;
    }
    if !escrever(&dll, GANCHO) {
        crate::log("nascimento: não consegui escrever a DLL do gancho na pasta de configuração");
        return None;
    }
    let _ = std::fs::write(dir.join("versao.txt"), env!("CARGO_PKG_VERSION"));
    crate::log(&format!(
        "nascimento: ajudante extraído em {}",
        dir.display()
    ));
    Some(exe)
}

fn nome_do_pid(pid: u32) -> Option<String> {
    unsafe {
        let h = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, 0, pid);
        if h.is_null() {
            return None;
        }
        let mut buf = [0u16; 1024];
        let mut n = buf.len() as u32;
        let ok = QueryFullProcessImageNameW(h, 0, buf.as_mut_ptr(), &mut n);
        CloseHandle(h);
        if ok == 0 {
            return None;
        }
        let cheio = String::from_utf16_lossy(&buf[..n as usize]);
        let nome = cheio.rsplit(['\\', '/']).next().unwrap_or(&cheio);
        Some(nome.to_lowercase())
    }
}

/// Nomes dos processos vivos agora, em minúsculas e com extensão.
pub fn processos() -> Vec<String> {
    let mut pids = vec![0u32; 4096];
    let mut bytes: u32 = 0;
    let ok = unsafe {
        EnumProcesses(
            pids.as_mut_ptr(),
            (pids.len() * std::mem::size_of::<u32>()) as u32,
            &mut bytes,
        )
    };
    if ok == 0 {
        return Vec::new();
    }
    let quantos = (bytes as usize / std::mem::size_of::<u32>()).min(pids.len());
    let mut v = Vec::with_capacity(quantos);
    for pid in &pids[..quantos] {
        if *pid == 0 {
            continue;
        }
        if let Some(nome) = nome_do_pid(*pid) {
            v.push(nome);
        }
    }
    v
}

/// O ajudante procura o processo pelo nome sem a extensão.
fn sem_extensao(nome: &str) -> String {
    let n = nome.trim();
    if n.to_lowercase().ends_with(".exe") {
        n[..n.len() - 4].to_string()
    } else {
        n.to_string()
    }
}

/// Chama o ajudante para o processo que acabou de aparecer.
///
/// Ele mesmo espera até 300 s pelo processo, injeta o gancho nas threads, tira
/// a legenda dentro do `CreateWindowEx` e sai sozinho. Não é preciso esperar
/// nada aqui: o ajudante roda escondido e não segura a interface.
pub fn chamar(processo: &str, largura: i32, altura: i32) -> bool {
    let (Some(exe), Some(dir)) = (garantir(), pasta()) else {
        return false;
    };
    let log = dir.join("nascimento.log");
    let mut cmd = Command::new(&exe);
    cmd.arg(sem_extensao(processo))
        .arg(largura.max(1).to_string())
        .arg(altura.max(1).to_string())
        .arg(&log)
        .arg("gancho")
        .current_dir(&dir);
    #[allow(unused_imports)]
    use std::os::windows::process::CommandExt;
    cmd.creation_flags(SEM_JANELA);
    match cmd.spawn() {
        Ok(_) => {
            crate::log(&format!(
                "nascimento: ajudante chamado para {processo} em {largura}x{altura}; log em {}",
                log.display()
            ));
            true
        }
        Err(e) => {
            crate::log(&format!("nascimento: não consegui rodar o ajudante: {e}"));
            false
        }
    }
}

/// Vigia processos num thread próprio: quando um perfil com `nascimento`
/// aparece pela primeira vez, o ajudante é chamado uma vez.
///
/// Enumeração de processos no thread da interface era exatamente o tipo de
/// trabalho que fazia a janela parar de responder, então isto roda fora dele.
pub fn vigiar() {
    std::thread::spawn(|| {
        let mut antes = processos();
        let mut pendentes: Vec<String> = Vec::new();
        loop {
            std::thread::sleep(std::time::Duration::from_millis(700));
            let agora = processos();
            for p in &agora {
                if !antes.contains(p) && !pendentes.contains(p) {
                    pendentes.push(p.clone());
                }
            }
            if pendentes.is_empty() {
                antes = agora;
                continue;
            }
            let mut atendidos: Vec<String> = Vec::new();
            for p in &pendentes {
                if !agora.contains(p) {
                    // Sumiu antes de dar tempo: não há o que prender.
                    atendidos.push(p.clone());
                    continue;
                }
                match crate::pedido_nascimento(p) {
                    crate::PedidoNascimento::Chamar {
                        processo,
                        largura,
                        altura,
                    } => {
                        chamar(&processo, largura, altura);
                        atendidos.push(p.clone());
                    }
                    crate::PedidoNascimento::Ignorar => atendidos.push(p.clone()),
                    // Configuração ocupada por uma ação em curso: tenta no
                    // próximo tique, sem prender a interface.
                    crate::PedidoNascimento::Ocupado => {}
                }
            }
            pendentes.retain(|p| !atendidos.contains(p));
            antes = agora;
        }
    });
}
