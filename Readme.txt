for creating table : write below 2 lines in console
Add-Migration InitialCreate
Update-Database
before write these 2 lines first add classes in models and then appdbcontext class in data  then add connection line in appsetting.json then call appdbcontext.cs in program.cs

======================
create Folder : Controllers
Models
DTOs
Data
Repositories
Services
=========================================================================
install  packages: 
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer
Install-Package EPPlus (for Excel upload)
/////
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.6
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.6
Install-Package Microsoft.EntityFrameworkCore.Design -Version 8.0.6
==================================================
Database : SmartERP_DB
Tables : Users , Items , Orders 
Entities : User :- Id,Name,Email,Password,Role
		   Item :- Id,Name,Category,Quantity
		   Order :- Id,CustomerName,ProductName,Quantity,Status
===================
git --version
winget install --id Git.Git -e --source winget
====================================