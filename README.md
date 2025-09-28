# Desafio Fundamentos .NET - Sistema de Estacionamento

## 🅰️ Descrição

Este projeto consiste em um **sistema de gerenciamento de estacionamento**, desenvolvido como desafio do módulo de Fundamentos da trilha .NET da DIO.  

O sistema permite:

- Cadastrar veículos por placa
- Remover veículos e calcular o valor total de permanência
- Listar veículos estacionados
- Validar placas conforme os formatos antigos e do modelo Mercosul do Brasil
- Garantir entrada de dados correta através de mensagens claras e laços de repetição

---

## 📋 Funcionalidades

1. **Adicionar veículo**
   - Solicita a placa do veículo
   - Valida a placa (formato antigo e Mercosul)
   - Evita duplicidade de cadastro

2. **Remover veículo**
   - Solicita a placa
   - Verifica se o veículo está cadastrado
   - Solicita quantidade de horas estacionadas
   - Calcula e exibe o valor total
   - Remove o veículo da lista

3. **Listar veículos**
   - Mostra todos os veículos estacionados
   - Caso não haja veículos, exibe mensagem informativa

4. **Encerrar sistema**
   - Encerra a execução do programa

---

## ⚙️ Tecnologias

- C# (.NET 8.0)
- Console Application
- Regex para validação de placas

---

## 🛠️ Como rodar o projeto

1. Clone o repositório:

```bash
git clone https://github.com/Neto-Jaime/Trilha-.NET---Fundamentos
