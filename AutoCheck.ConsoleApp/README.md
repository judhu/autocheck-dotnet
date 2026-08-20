# AutoCheck .NET - Motor de Vistoria Veicular

## Sobre o projeto

O AutoCheck .NET é uma aplicação de console desenvolvida em C# para realizar o processamento de vistorias técnicas de veículos.

O sistema permite cadastrar e avaliar diferentes tipos de veículos:

- Carro
- Moto
- Caminhão

Durante a vistoria, cada item recebe um dos seguintes status:

- Bom
- Regular
- Ruim

Com base nesses resultados, o sistema calcula a pontuação, o percentual de aprovação e a classificação final do veículo.

## Objetivo

O objetivo do projeto é simular um motor de vistoria utilizado por empresas do setor automotivo para auxiliar na análise das condições de um veículo antes da compra, revenda ou aceitação como parte de pagamento.

## Regras de pontuação

Cada item da vistoria recebe uma pontuação:

| Status | Pontuação |
|---|---:|
| Bom | 10 pontos |
| Regular | 5 pontos |
| Ruim | 0 pontos |

O percentual é calculado comparando a pontuação obtida com a pontuação máxima possível.

### Classificação

| Percentual | Classificação |
|---|---|
| 90% a 100% | Aprovado com Excelência |
| 60% a 89% | Aprovado com Apontamentos |
| 0% a 59% | Reprovado na Vistoria |

## Tipos de veículos

### Carro

Possui o atributo específico:

- Quantidade de portas

Também possui checklist específico, incluindo itens como:

- Estepe e Macaco
- Triângulo de Sinalização
- Ar Condicionado Funcional

### Moto

Possui o atributo específico:

- Cilindradas

Seu checklist inclui itens relacionados à motocicleta, como:

- Kit Transmissão/Corrente
- Manetes de Freio/Embreagem
- Pezinho Lateral

### Caminhão

Possui os atributos:

- Quantidade de eixos
- Capacidade de carga em toneladas

Seu checklist inclui itens como:

- Tacógrafo
- Sistema de Freios a Ar
- Trava e Lona da Caçamba

## Conceitos de C# e POO utilizados

Neste projeto foram aplicados conceitos estudados no Módulo 01:

- Tipos primitivos (`string`, `int`, `double` e `bool`);
- Classes e objetos;
- Propriedades;
- Construtores;
- Encapsulamento;
- Herança;
- Polimorfismo;
- `virtual` e `override`;
- `List<T>`;
- `foreach`;
- `if/else`;
- `while`;
- `Console.ReadLine`;
- `Console.WriteLine`.

A classe `Veiculo` funciona como classe base para `Carro`, `Moto` e `Caminhao`.

A classe `ItemVistoria` representa cada item avaliado durante a inspeção.

A classe `MotorVistoria` concentra as regras de pontuação, cálculo do percentual, classificação e geração do relatório.

## Estrutura do projeto

```text
AutoCheck-.Net/
│
├── AutoCheck.ConsoleApp/
│   ├── Models/
│   │   ├── ItemVistoria.cs
│   │   ├── Veiculo.cs
│   │   ├── Carro.cs
│   │   ├── Moto.cs
│   │   └── Caminhao.cs
│   │
│   ├── Services/
│   │   └── MotorVistoria.cs
│   │
│   ├── Program.cs
│   └── AutoCheck.ConsoleApp.csproj
│
├── .gitignore
└── README.md