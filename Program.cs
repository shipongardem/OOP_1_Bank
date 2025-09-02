/*
Exercício Programação Orientada a Objetos - Microsoft Learn
Disponível em inglês no link:
https://microsoftlearning.github.io/mslearn-develop-oop-csharp/Instructions/Labs/l2p2-lp1-m1-exercise-create-classes-and-objects-in-csharp.html

Exercise scenario
Suppose you’re helping a non-profit company with a software project. 
You have experience creating structured apps in C#, but no experience with object-oriented programming. 
You need to gain experience before starting work on the company software. 
You decide to create a simple banking app that includes “BankCustomer” and “BankAccount” classes.

This exercise includes the following tasks:

Create a console app and a class named BankCustomer.
Update the Program.cs file to create instances of the BankCustomer class.
Add public fields and updated constructors to the BankCustomer class.
Update the BankCustomer class using static members to ensure unique customer IDs.
Create a class named BankAccount that implements private, public, and static members.

 MICROSOFT_OOP_1_BANK -> Solution Folder | Pasta da Solução
     Classes_M1 -> Project Folder | Pasta do Projeto
         Dependencies
         Program.cs -> Localizada por praxe na Pasta do Projeto
*/

using Classes_M1;

string firstName = "Tim";
string lastName = "Shao";

BankCustomer customer1 = new BankCustomer(firstName, lastName);

firstName = "Lisa";
BankCustomer customer2 = new BankCustomer(firstName, lastName);

firstName = "Sandy";
lastName = "Zoeng";
BankCustomer customer3 = new BankCustomer(firstName, lastName);

Console.WriteLine($"BankCustomer 1: {customer1.FirstName} {customer1.LastName} {customer1.CustomerId}");
Console.WriteLine($"BankCustomer 2: {customer2.FirstName} {customer2.LastName} {customer2.CustomerId}");
Console.WriteLine($"BankCustomer 3: {customer3.FirstName} {customer3.LastName} {customer3.CustomerId}");

BankAccount account1 = new BankAccount(customer1.CustomerId);
BankAccount account2 = new BankAccount(customer2.CustomerId, 1500, "Checking");
BankAccount account3 = new BankAccount(customer3.CustomerId, 2500, "Checking");

Console.WriteLine($"Account 1: Account # {account1.AccountNumber}, type {account1.AccountType}, balance {account1.Balance}, rate {BankAccount.InterestRate}, customer ID {account1.CustomerId}");
Console.WriteLine($"Account 1: Account # {account2.AccountNumber}, type {account2.AccountType}, balance {account2.Balance}, rate {BankAccount.InterestRate}, customer ID {account2.CustomerId}");
Console.WriteLine($"Account 1: Account # {account3.AccountNumber}, type {account3.AccountType}, balance {account3.Balance}, rate {BankAccount.InterestRate}, customer ID {account3.CustomerId}");