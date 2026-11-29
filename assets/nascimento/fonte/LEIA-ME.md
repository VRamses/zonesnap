# Fonte do ajudante de nascimento

Os dois binários de `assets/nascimento/` são gerados a partir dos arquivos
desta pasta. Eles vão embutidos no `zonesnap.exe` e são extraídos para
`%APPDATA%\ZoneSnap\nascimento` na abertura do programa.

| arquivo | o que é |
|---|---|
| `nascimento.cs` | fonte do `nascimento.exe`, o ajudante que acha o processo e injeta a DLL |
| `nascimento-hook.c` | fonte da `nascimento-hook.dll`, o gancho `WH_CBT` que roda dentro do jogo |

Os dois são de 32 bits porque o Civilization V é de 32 bits: um processo de 32
bits não carrega DLL de 64 bits.

## Como recompilar

O ajudante, com o compilador do .NET Framework de 32 bits (o mesmo que gerou o
binário deste repositório, conferido em 29/11/2026: 14336 bytes, máquina `0x14C`):

```
C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe /nologo /target:winexe /platform:x86 /out:nascimento.exe nascimento.cs
```

A DLL, no prompt de desenvolvedor x86 do Visual Studio (o `cl.exe` não vem no
Windows; use o Build Tools com o componente de C++):

```
cl /nologo /LD /O2 /Fe:nascimento-hook.dll nascimento-hook.c user32.lib
```

Depois de recompilar, copie os dois binários para `assets/nascimento/`, rode
`pnpm --dir ui build` e `cargo build --release`, e apague a pasta
`%APPDATA%\ZoneSnap\nascimento` (o ZoneSnap reextrai na próxima abertura, ou
sozinho quando o `versao.txt` não combina com a versão do programa).
