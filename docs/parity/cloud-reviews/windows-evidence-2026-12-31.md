# Coleta de evidências no Windows

## B397 · Comando de batalha de X3

Faça a coleta **antes de atualizar a instalação afetada**. O comando
`$22` foi confirmado no [estudo de Godkarmachine](../x3-godkarmachine-introduction.md).
O objetivo é identificar o conteúdo que o executável encontra, incluindo
o banco `$51` que a extração anterior podia omitir.

Abra o PowerShell 7.2 ou mais recente na raiz do repositório atualizado.
Aponte `$instalacao` para a pasta que contém o executável com o problema.
O exemplo gera um arquivo novo na pasta temporária.

```powershell
$instalacao = 'C:\Jogos\XSharp'
$relatorio = Join-Path $env:TEMP ("XSharp-B397-" + [guid]::NewGuid().ToString('N') + ".json")
./tools/Get-X3BattleEvidence.ps1 -Installation $instalacao -OutputFile $relatorio
$relatorio
```

O [coletor](../../../tools/Get-X3BattleEvidence.ps1) lê apenas os recursos
necessários. Para um host padrão, `Sounds/Native/X3/Music` dentro de
`XSharp.Assets.X3.dll` tem precedência sobre os arquivos em
`Assets\Sounds\Native\X3\Music`. A seleção ocorre separadamente para o
manifesto e para a faixa. Se houver uma cópia externa ignorada, o relatório
indica `manifestShadowsFile` ou `trackShadowsFile`.

Envie o JSON junto com a identificação da versão do jogo. O relatório
omite o caminho de instalação e os dados sonoros. A entrada esperada é
34 em decimal. A sequência de bancos é `[81, 78, 79, 80, 82]`. A ausência
de `captureBanks` significa que o banco não pôde ser confirmado pelo
manifesto. Um `track-hash-mismatch` indica que o SHA-256 da faixa não bate
com o valor declarado. Guarde o diretório original enquanto o caso estiver
aberto. Uma lista vazia em `issues` indica consistência local. Para concluir
a análise ainda é necessário comparar a origem da extração e o conteúdo
instalado com a distribuição corrigida.
