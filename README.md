# SMF_SistemadeMoritoramentoFinanceiro

Este é um aplicativo desktop moderno desenvolvido em **C#** com **WPF (Windows Presentation Foundation)**. O sistema atua como um painel de controle (Dashboard) financeiro, consumindo dados de uma API REST e exibindo o histórico de transações e o resumo de saldos de forma clara e intuitiva.

## ✨ Funcionalidades

* **Sincronização com API:** Consome dados de transações financeiras em tempo real através de requisições HTTP.
* **Cache Local (Offline):** Salva as transações num banco de dados local utilizando o Entity Framework, garantindo que os dados não sejam perdidos a cada reinicialização.
* **Resumo Financeiro Automático:** Calcula dinamicamente o total de Entradas, Saídas e o Saldo Disponível com base no histórico baixado.
* **Interface Moderna (UI/UX):** Layout responsivo, utilizando bordas arredondadas, efeitos de sombra (DropShadow) e feedback visual (Hover) nos botões.
* **Padrão MVVM:** Código limpo e desacoplado, separando a lógica de negócios da interface gráfica.

## 🛠️ Tecnologias e Padrões Utilizados

* **Linguagem:** C# (.NET)
* **Interface Gráfica:** WPF (XAML)
* **Arquitetura:** MVVM (Model-View-ViewModel)
* **Comunicação:** `HttpClient` para requisições a APIs RESTful
* **Manipulação de Dados:** LINQ
* **Banco de Dados Local:** Entity Framework Core (`AppDbContext`)
* **Transferência de Dados:** DTOs (Data Transfer Objects)

## 📁 Estrutura do Projeto

O projeto está organizado seguindo o padrão MVVM:

* **`/Views` (XAML):** Contém a `MainWindow.xaml`, responsável exclusivamente pela apresentação visual (UI) e Bindings.
* **`/ViewModels`:** Contém a `MainViewModel.cs`, que age como o "cérebro" da tela, gerenciando os comandos, a lista de `Transacoes` (ObservableCollection) e os cálculos do resumo financeiro.
* **`/Models` / `/Data`:** Contém as classes que representam o banco de dados (`TransacaoData`) e o contexto do Entity Framework.
* **`/DTOs`:** Contém as classes (`TransacaoDTO`) utilizadas para transportar os dados da API de forma leve para a interface.
* **`/Commands`:** Implementação do `RelayCommand` (ou `ICommand`) para gerenciar as ações de clique na interface sem sujar o Code-Behind.

## 🚀 Como Executar o Projeto

### Pré-requisitos
* [.NET SDK](https://dotnet.microsoft.com/download) instalado na sua máquina.
* Visual Studio 2022 (Recomendado).
* **API Backend:** A API de transações deve estar em execução no endereço `http://localhost:5293`.

### Passos
1. Clone este repositório para a sua máquina local.
2. Abra o arquivo da solução (`.sln`) no Visual Studio.
3. Certifique-se de que o backend (API) está a rodar e a escutar na porta `5293`.
4. Defina o projeto `TransacaoInterface` como o projeto de inicialização.
5. Pressione `F5` ou clique em **"Iniciar"** para rodar o aplicativo.
6. Na tela inicial, clique no botão **"Atualizar Dados"** para buscar as informações mais recentes da API.

## 📈 Próximas Atualizações (Roadmap)

- [ ] Implementar filtros por período (ex: últimos 30 dias).
- [ ] Adicionar gráficos visuais (Gráfico de Pizza ou Barras) para categorizar despesas.
- [ ] Melhorar a identificação de "Entradas" e "Saídas" com base na categoria ou sinal do valor.
- [ ] Exibir indicadores de carregamento (Loading spinner) enquanto a API é consumida.

---
*Desenvolvido com dedicação para estudos de arquitetura WPF e consumo de APIs.*
