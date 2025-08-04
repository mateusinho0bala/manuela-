create database logins;
use logins;




create table funcionarios(
	id double PRIMARY KEY AUTO_INCREMENT,
    cpf varchar(15),
    nome_completo varchar (30),
    clube_atual varchar(30),
    nome_usuario varchar (30),
    senha varchar (30)
); 


INSERT INTO funcionarios (
	cpf, nome_completo, clube_atual, nome_usuario, senha ) VALUES ("816.552.899-85", "Henry Kauan", "Real Madrid", "henry_kauan", "123456");




select * from funcionarios;


SELECT id, nome_jogador FROM jogadores;
CREATE TABLE jogadores (
	id INT PRIMARY KEY AUTO_INCREMENT,
    nome_jogador VARCHAR(255),
    time_jogador VARCHAR(255)
);


SELECT * FROM jogadores;


INSERT INTO jogadores (nome_jogador, time_jogador)
VALUES 
  ('Vinícius Júnior', 'Real Madrid'),
  ('Jude Bellingham', 'Real Madrid');


INSERT INTO jogadores (nome_jogador, time_jogador)
VALUES 
  ('Benzema', 'Real Madrid');


SELECT * FROM jogadores;
