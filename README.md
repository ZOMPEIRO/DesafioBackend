Orientações


Tcologias utilizadas:
-C#;
-.Net;
-Entity Frameworrk;
-SQLServer;
-Postman;

1 - Para download do repositório pode ser usado o git clone.
2 - Abrir o projeto no Visual Sudio Code.
3 -  Entrar do Visual studio Abrir o Temnial digittar os comandos dotnet build e e seguida dotnet run.

4 - Lista usuarios Pelo Postman.
  - Selecionar Get colocar rota http://localhost:XXXX/Usuarios
  - XXX = é a porta da conexao que vai aparecer no terminal após o comando dotnet run 

<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/039e966b-c3b3-4e07-9371-33415794e5cc" />




5 -  Busca usuario por ID
- Selecionar Get colocar rota http://localhost:XXXX/Usuarios/id
- id do do usuario
-
- <img width="1920" height="1080" alt="Teste busca pr Id" src="https://github.com/user-attachments/assets/8c8a6ddc-8da2-465c-a6e6-5dcaab636e31" />




6 - Add usuario
- Selecionar POST;
- Colocar rota http://localhost:XXXX/Usuarios ;
- Selecionar Body, raw e JSON;
- inserir o JSON no campo abaixo com apenas o nome email do Usuario, os demais atributos são gerados automatiamente.

<img width="1920" height="1080" alt="Teste inclusao usuario" src="https://github.com/user-attachments/assets/16f413e4-4865-496c-9e6f-9dcba7bcf890" />




SELECT no SQLSERVER 

<img width="1920" height="1080" alt="Captura de tela 2025-10-02 203323" src="https://github.com/user-attachments/assets/a6e858ea-6bc0-4aae-a3a3-eef02a815572" />


7 - Para executar os testes, abrir o terminal e digitar a instrucao dotnet test .



