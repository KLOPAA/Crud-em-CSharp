create database bdempresa;
use bdempresa;

create table tblcliente(
id int primary key auto_increment not null,
nome varchar(100) not null,
telefone varchar(100) not null,
sexo varchar(100) not null
);

create table tblfornecedor(
id int primary key auto_increment not null,
RazaoSocial varchar(100) not null,
telefone varchar(100) not null,
cnpj varchar(100) not null
);

select * from tblcliente;
select * from tblfornecedor;