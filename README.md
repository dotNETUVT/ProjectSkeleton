# Minesweeper

Un joc de Minesweeper facut in C# cu .NET 10 si SDL2 pornind de la ProjectSkeleton.

## Rulare proiect

```
dotnet run
```

## Cum se joaca

- Jucatorul va incepe in meniul principal de unde acesta poate alege dificulatea

- Exista 3 nivele de dificultate: usor (9x9), mediu (16x16) si greu (16x30)

- Nivelul de dificulate poate fi ales din meniul principal prin click

- Pentru a descoperi o celula jucatorul poate apasa click stanga

- Pentru a plasa un steag jucatorul poate apasa click dreapta

- Pentru a reseta jocul, jucatorul poate apasa tasta R

- Pentru a schimba dificulatea jucatorul poate folosi tastele 1 (easy), 2 (medium), 3 (hard)

## Conditii de castig si pierdere

- Jucatorul castiga daca descopera toate celulele fara mine

- Jucatorul pierde daca da click pe o celula cu o mina

## Features

- 3 dificultati (easy, medium, hard)
- Timer si best time salvat pe disk
- Meniu principal cu cele mai bune timpuri

## Screenshot

![Menu](assets/menu.png)
![Play](assets/play.png)

## AI Usage

Am folosit Claude Sonnet 4.6 pentru asistenta si generare de cod