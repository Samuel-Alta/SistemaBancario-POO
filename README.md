# Sistema Bancário - POO em C#

Projeto desenvolvido para consolidar na prática os pilares da Programação Orientada a Objetos (POO) utilizando C# e .NET.

## Conceitos Aplicados
- **Encapsulamento e Propriedades:** Proteção de saldo com `protected set`.
- **Construtores e Herança:** Reaproveitamento de regras entre `ContaBancaria` e `ContaCorrente` utilizando `: base(...)`.
- **Polimorfismo:** Sobrescrita de comportamento no método `Sacar` (`virtual` e `override`) para aplicar taxa operacional na Conta Corrente.
- **Interfaces:** Contrato `ITributavel` aplicado a classes distintas (`ContaCorrente` e `SeguroDeVida`) para cálculo unificado de tributos.

## Como executar
dotnet run