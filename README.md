# X-GEN

## Descriere

**X-GEN** este un joc de tip topdown shooter pe tematica de jocuri **Vampire Survivors**, ideea de baza ii supravietuiesti cat mai mult timp intr-o arena plina de mobi, iar cu cat rezisti mai multe wavuri cu atat devine mai greu dar si abilitati deblochezi mai multe si devii mai puternic

## Gameplay

Jocul incepe in urmatorul fel, te spawnezi in mijlocul hartii si esti pus direct in actiune ca sa omori mobi trecand wavuri. Primesti puncte de xp si cresti in nivel si deblochezi upgradeuri, poti alege intre diferite abilitati, cum ar fi:
- Cresterea vietii maxime
- Regen
- Distanta de colectare
- Viteza de atac mai mare
- Multi-shot
- Auto-aim 
- Chain-Lightning
- Piercing

Pe masura ce avansezi prin waveuri, apar inamici noi:
- **Zombie** - inamici de baza, lenti
- **Skeleton** - mai rapid decat zombie
- **Mage** - au atac range si hp mult
- **Bringer of Death** - au atac range dureros si mai mult hp
- **Necromancer** - poate chema inamici din toate categoriile de mai sus

Harta mare, camera urmareste personajul, poti sa te misti in orice directie folosind **WASD**, iar **mouse-ul** tii apasat si il folosesti pentru a indrepta arma spre mobi. Scopul principal este sa obtii un scor cat mai mare si sa bati recordul personal, care se salveaza intre sesiuni si se afiseaza la final cand pierzi. ESC pentru a intra in settings pentru restart sau a iesi din joc.

## Meniuri
Exista 4 meniuri:
- Main menu unde incepi jocul
- Settings adaugat de desing si pentru restart
- Upgrade menu pentru a selecta upgradul
- Result care afiseaza statistica

## Interfata

In timpul jocului, interfata afiseaza:
- Xpul curenta si nivelul
- Waveul curent si cati inamici au mai ramas
- HP bar
- Statistici detaliate cum viata, damage, viteza atac, pickup range..

La sfarsitul jocului, apare un ecran de **Game Over** care arata:
- Scorul final
- last level
- Waveuri completate
- Numarul de mobi ucisi
- Damageul total facut
- Timpul supravetuit
- Scorul total
- Rank S, A, B, C, D in functie de scor
- Best score 

## Screenshots

### Main Menu
![Main Menu](Photos_and_Video/Main_Menu.png)

### Gameplay 
![Map and UI](Photos_and_Video/Map_UI.png)

### Upgrades Menu
![Upgrades Menu](Photos_and_Video/Upgrdes.png)

### Settings Menu
![Settings Menu](Photos_and_Video/Settings.png)

### Final Score
![Final Score](Photos_and_Video/Final_Score.png)

## Demonstari
- LINQ
- Generics
- Interfaces 
- Inheritance  
- Pattern matching

## Testare
- Jocul se porneste fara warnings
- Contine TreatWarningsAsErrors true
- Testat de colegi Max Wave 20


## AI
Aproare toata grafica o fost facuta cu Ai "Nano Banana" aseturile pentru animatii sunt luate de pe net, partile principale de utilizarea a Ai sunt revizuire idei de implementare, testare si rezolvare baguri care apareau pe parcurs si unele implemetari, cel mai des in gamelogic, gamerender si implementare UI si unele mecanici.


### Comenzi de rulare
dotnet restore
dotnet build
dotnet run