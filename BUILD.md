# Centralização de Pacotes e Build

Este projeto utiliza **Central Package Management** do .NET para gerenciar pacotes e propriedades de build de forma centralizada.

## 📁 Estrutura de Arquivos

### Directory.Build.props
Centraliza **todas as propriedades de build** para todos os projetos da solução:
- Target Framework (.NET 10)
- Configurações de compilação
- Versionamento
- Metadados do assembly
- Análise de código
- Configurações de Debug/Release

### Directory.Packages.props
Centraliza o **gerenciamento de versões de pacotes NuGet**:
- Todas as versões de pacotes são definidas aqui
- Projetos referenciam pacotes sem especificar versão
- Garante consistência de versões em toda a solução

### Directory.Build.targets
Define **targets customizados do MSBuild**:
- Execução de tarefas antes/depois do build
- Validações customizadas
- Automações de build

## 🚀 Como Usar

### Adicionar um Novo Pacote

1. **Adicionar a versão no `Directory.Packages.props`:**
```xml
<PackageVersion Include="Newtonsoft.Json" Version="13.0.3" />
```

2. **Referenciar no projeto (sem versão):**
```xml
<PackageReference Include="Newtonsoft.Json" />
```

### Atualizar Versão de um Pacote

Basta atualizar a versão no `Directory.Packages.props`. Todos os projetos que usam esse pacote serão atualizados automaticamente.

### Adicionar Propriedades de Build

Edite o `Directory.Build.props` para adicionar propriedades que serão aplicadas a todos os projetos:

```xml
<PropertyGroup>
  <MinhaPropriedade>ValorAqui</MinhaPropriedade>
</PropertyGroup>
```

### Sobrescrever Propriedades em Projeto Específico

Se precisar sobrescrever uma propriedade em um projeto específico, basta adicionar no `.csproj`:

```xml
<PropertyGroup>
  <GenerateDocumentationFile>false</GenerateDocumentationFile>
</PropertyGroup>
```

### Adicionar Targets Customizados

Edite o `Directory.Build.targets` para adicionar automações:

```xml
<Target Name="MeuTarget" AfterTargets="Build">
  <Message Text="Executando após o build!" />
</Target>
```

## ✅ Vantagens

- ✅ **Consistência**: Todas as propriedades e versões centralizadas
- ✅ **Manutenção**: Atualizar uma vez, aplicar em todos os projetos
- ✅ **Menos código**: Arquivos .csproj mais limpos e simples
- ✅ **Controle**: Fácil visualização de todas as dependências
- ✅ **Segurança**: Evita versões inconsistentes de pacotes

## 📝 Comandos Úteis

### Restaurar pacotes
```bash
dotnet restore
```

### Verificar dependências
```bash
dotnet list package
```

### Verificar pacotes desatualizados
```bash
dotnet list package --outdated
```

### Verificar vulnerabilidades
```bash
dotnet list package --vulnerable
```

### Build da solução
```bash
dotnet build
```

### Build em Release
```bash
dotnet build -c Release
```

## 🔧 Configuração Atual

- **Target Framework**: .NET 10
- **Language Version**: Latest
- **Nullable**: Enabled
- **ImplicitUsings**: Enabled
- **Central Package Management**: Enabled

## 📚 Documentação

- [Central Package Management](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management)
- [Directory.Build.props](https://learn.microsoft.com/en-us/visualstudio/msbuild/customize-by-directory)
- [MSBuild Targets](https://learn.microsoft.com/en-us/visualstudio/msbuild/msbuild-targets)
