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

## Testes Realizados

O sistema foi testado com diferentes tipos de veículos e cenários de vistoria.

### 🚗 BYD Dolphin

- Tipo: Carro
- Marca: BYD
- Modelo: Dolphin
- Ano: 2024
- Quilometragem: 18.500 km
- Portas: 5
- Pontuação: 55/60
- Percentual: 91,7%
- Resultado: Aprovado com Excelência
- Observação: Estepe e Macaco requer revisão preventiva.

### 🏍️ Suzuki Hayabusa

- Tipo: Moto
- Marca: Suzuki
- Modelo: Hayabusa
- Ano: 2025
- Quilometragem: 2.000 km
- Cilindradas: 1.340
- Pontuação: 60/60
- Percentual: 100%
- Resultado: Aprovado com Excelência
- Observação: Nenhuma pendência identificada.

### 🚛 Scania R 450

- Tipo: Caminhão
- Marca: Scania
- Modelo: R 450
- Ano: 2023
- Quilometragem: 150.000 km
- Eixos: 6
- Capacidade de carga: 30 toneladas
- Pontuação: 35/60
- Percentual: 58,3%
- Resultado: Reprovado na Vistoria
- Observações:
  - Tacógrafo: reparo obrigatório.
  - Trava e Lona da Caçamba: reparo obrigatório.
  - Sistema de Freios a Ar: revisão preventiva.

### Resultado dos testes

Os testes demonstraram o funcionamento do sistema para:

- Carros
- Motos
- Caminhões
- Diferentes atributos específicos de cada veículo
- Cálculo de pontuação
- Cálculo percentual
- Classificação da vistoria
- Identificação de itens de atenção
- Identificação de itens críticos

## 🎥 Vídeo de Apresentação

[Assistir à apresentação do AutoCheck .NET](https://drive.google.com/drive/folders/1bD-q-NXfhE5loX5M_q5rgTJXKvq2M6lb?usp=sharing)