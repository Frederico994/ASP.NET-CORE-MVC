# ASP.NET-CORE-MVC

#docker
docker compose up -d

# correr aplicação
dotnet run

# corre e atualiza automático sem precisar de parar de correr para atulizar
dotnet watch run 

# Fazer a Imigração
dotnet ef migrations add CriarTabelaDepartments

dotnet ef database update
