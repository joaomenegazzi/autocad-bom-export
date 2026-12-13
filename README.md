# AutoCAD BOM Export

**Plugin para AutoCAD em C#/.NET que gera automaticamente a lista de materiais (BOM) de um desenho.**

Desenvolvido durante o estágio supervisionado em uma empresa de sistemas de irrigação, para substituir a contagem manual de peças nos projetos. Publicado com autorização da empresa.

## O que faz

Ao executar o comando `BOMEXPORT_UI` no AutoCAD, o plugin abre uma janela de opções e:

1. **Percorre os blocos** do Model Space e dos layouts do desenho.
2. **Lê os atributos** de cada bloco — `CODE`, `DESC` e `QTY`. Se não houver código, usa o nome do bloco.
3. **Expande blocos aninhados** (opcional), multiplicando as quantidades pelo bloco pai — um conjunto com 4 aspersores, inserido 3 vezes, conta 12 aspersores.
4. **Agrupa e soma** os itens por código, descrição, layer e espaço.
5. **Exporta** a lista em **CSV**, **Excel (.xlsx)** ou **PDF**.
6. **Salva o histórico** em um banco SQLite local (opcional).

Opções da janela: filtro por layer, inclusão de referências externas (XREFs), expansão de blocos aninhados, formato de saída e gravação no banco.

## Tecnologias

| Uso | Tecnologia |
| --- | --- |
| Linguagem | C# |
| Integração com o AutoCAD | AutoCAD .NET API (`acdbmgd`, `acmgd`, `AcCoreMgd`) |
| Interface | Windows Forms |
| Excel | ClosedXML |
| PDF | PdfSharp / MigraDoc |
| Persistência | System.Data.SQLite |

## Estrutura

```
src/
├── BomPlugin.cs                 Comando BOMEXPORT_UI registrado no AutoCAD
├── Models/PartItem.cs           Item da lista (código, descrição, quantidade, layer, espaço)
├── Services/BomReader.cs        Leitura recursiva dos blocos e atributos
├── Services/ExportService.cs    Exportação para CSV, Excel e PDF
├── Persistence/SqlitePersistence.cs   Gravação e consulta no SQLite
└── UI/ExportForm.cs             Janela de opções
bundle/PackageContents.xml       Manifesto para instalação via ApplicationPlugins
tools/dev.scr                    Script que carrega o plugin durante o desenvolvimento
```

## Status

O plugin foi usado e testado no AutoCAD em 2024, com exportação para CSV, Excel e PDF funcionando. O arquivo de projeto está configurado para `net9.0`; para compilar novamente, ajuste o `TargetFramework` ao runtime da versão do AutoCAD em uso — .NET Framework 4.8 até o AutoCAD 2024 e .NET 8 a partir do AutoCAD 2025 — e habilite o Windows Forms (`<UseWindowsForms>true</UseWindowsForms>`).

## Como compilar

1. Defina a variável de ambiente `ACAD_DIR` apontando para a pasta de instalação do AutoCAD (onde ficam `acdbmgd.dll`, `acmgd.dll` e `AcCoreMgd.dll`).
2. Ajuste o `TargetFramework` em `src/AutocadBomExport.csproj` conforme a seção acima.
3. Compile:

```powershell
dotnet build src/AutocadBomExport.csproj -c Release
```

## Como usar

**Durante o desenvolvimento:** no AutoCAD, digite `NETLOAD`, selecione `AutocadBomExport.dll` e execute `BOMEXPORT_UI`.

**Instalação permanente:** monte a pasta `AutocadBomExport.bundle` com o `PackageContents.xml` e a DLL em `Contents/Win64/`, e copie para uma pasta `Autodesk\ApplicationPlugins` (por exemplo, `%APPDATA%\Autodesk\ApplicationPlugins\`). Reinicie o AutoCAD.

Os blocos devem ter os atributos `CODE`, `DESC` e `QTY` para que a lista saia completa.

## Autor

**João Pedro dos Santos Menegazzi** — Engenharia de Software, UNINTER
[Portfólio](https://joaomenegazzi.github.io) · [GitHub](https://github.com/joaomenegazzi)
