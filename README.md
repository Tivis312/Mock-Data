# 🎲 Gerador de Massa de Dados — C#

Projeto iniciante em C# que gera **nomes, e-mails e CPFs aleatórios** para uso em testes e desenvolvimento.

---

## 💻 Demonstração

```
=== GERADOR DE MASSA DE DADOS ===

Pessoa 1:
  Nome:  Carla Oliveira
  Email: carla.oliveira83@gmail.com
  CPF:   471.920.385-06

Pessoa 2:
  Nome:  Felipe Santos
  Email: felipe.santos12@hotmail.com
  CPF:   309.174.852-91
```

---

## 🚀 Como rodar

**Pré-requisitos:** ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado.

```bash
# Clone o repositório
git clone https://github.com/seu-usuario/MockData.git

# Entre na pasta
cd MockData

# Rode o projeto
dotnet run
```

---

## 📁 Estrutura do projeto

```
MockData/
├── Program.cs          # Todo o código do programa
├── MockData.csproj     # Configuração do projeto .NET
├── TUTORIAL.md         # Passo a passo para recriar do zero
└── README.md
```

---

## 🧠 Conceitos utilizados

| Conceito | Onde aparece |
|---|---|
| `string[]` (arrays) | Lista de nomes, sobrenomes e domínios |
| `Random` | Sorteio de posições nos arrays |
| Funções | `GerarNome()`, `GerarEmail()`, `GerarCPF()` |
| `for` (loop) | Gera múltiplas pessoas e calcula dígitos do CPF |
| Interpolação de string | Monta o CPF formatado com `$"..."` |
| `.ToLower()` | Converte nome para minúsculo no e-mail |

---

## 📐 Como o CPF é gerado

O CPF tem 11 dígitos. Os **9 primeiros** são sorteados aleatoriamente. Os **2 últimos** (dígitos verificadores) são calculados pelo algoritmo oficial da Receita Federal:

```
Dígitos:   4  7  1  9  2  0  3  8  5
Pesos:    x10 x9 x8 x7 x6 x5 x4 x3 x2

Soma = 232  →  232 % 11 = 1  →  resto < 2  →  dígito = 0
```

Isso garante que todos os CPFs gerados são **matematicamente válidos**.

---

## 🤝 Contribuindo

Encontrou algum bug ou quer sugerir melhorias? Abra uma **Issue** ou envie um **Pull Request** — será muito bem-vindo!

---
