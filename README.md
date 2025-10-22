# 📝 Sistema de Gerenciamento de Tarefas

![Diagrama do Sistema](diagrama.png)

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=.net)
![C#](https://img.shields.io/badge/C%23-9C27B0?style=for-the-badge&logo=c-sharp)
![MySQL](https://img.shields.io/badge/MySQL-00758F?style=for-the-badge&logo=mysql)
![Swagger](https://img.shields.io/badge/Swagger-5C6169?style=for-the-badge&logo=swagger)


## 🔹 Introdução

O **Sistema de Gerenciamento de Tarefas** é uma API desenvolvida para **organizar e controlar tarefas de forma eficiente**, permitindo aos usuários criar, consultar, atualizar e deletar tarefas de maneira simples.  
O projeto foi desenvolvido com foco em boas práticas de programação, utilizando **.NET 8** e **Entity Framework Core** para comunicação com o banco de dados MySQL.  

Ele foi projetado para ser **extensível e escalável**, podendo ser facilmente integrado a front-ends, aplicativos móveis ou outras soluções corporativas.

---

## 🔹 Desenvolvimento

Durante o desenvolvimento, o sistema contemplou funcionalidades importantes:

- Criação de tarefas com **título, descrição, data e status** (`Pendente` ou `Finalizado`).  
- Consulta de tarefas com filtros por **título, data e status**.  
- Atualização e remoção de tarefas existentes.  
- Enum `Status` tratado como **texto no JSON**, garantindo legibilidade.  
- Documentação da API via **Swagger**, permitindo testes diretos pelo navegador.

O projeto segue o padrão **MVC**, com separação de **Models, Controllers e Context**, garantindo **manutenção e evolução fáceis**.

![Swagger da API](Tela.png)

---

## 🔹 Tecnologias Utilizadas

- **.NET 8** – Framework principal da API  
- **C#** – Linguagem de programação  
- **Entity Framework Core 9** – ORM para interação com banco de dados  
- **MySQL** (via Pomelo) – Banco de dados relacional  
- **Swashbuckle / Swagger** – Documentação interativa da API  
- **JSON** – Formato de troca de dados

---

## 📌 Observações

- O projeto está preparado para ser **extensível**, permitindo futuras implementações de autenticação, front-end ou integração com outros sistemas.  
- O Swagger permite **testar todos os endpoints** diretamente pelo navegador, tornando a API prática para desenvolvedores e testadores.  
# Gerenciamento-de-Tarefa
