# The upcoming game of the year !!!!
## To-do 

* |Fix movement| (kaip ir pataisyta, gal dar galima butu pakeisti air control ar drag/ sukurti savo gravity)
* |Padaryti kad inventoriuje galima right-clickinti ir atsidarys lentele| (Galima skirtingai paspausti, leftclick use, rightclick drop)
* |Sukurti Veikianti itemu tipa ( sukurti tools, kur kai usini, equipina)| padariau consumable
* |Pradeti kurti level design| ( inportintas probuilder package, kurti levelius toliau bus paprasta, yra pradzia)
* |Issiaiskinti ka as isvis darau| ( impossible)
* |Padaryti gameover screen, kai baigiasi gyvybes| (Labai paprastas gameover screen, leidzia restartinti, reik praplesti kai turesiu daugiau UI)
* |Pause menu| (Pause menu viska sustabdo, gal reiketu panaikinti jei planuoju multiplayer daryt)
* |Actual menu| (Sukurtas paprastas scene su 2 migtukais, ateityje reiks prideti settings ir extras)
* |Sukurtas Player stat langas kur matosi ka player turi uzsidejes, gali grazinti i inventoriu arba dropinti| (Kazkada reiks padaryti mini lentele, kuri atsidaro kai zaidejas nori daugiau optionu, bet tai labai velai nebent)
* |Sukurti structure placement mode| (Pirmas dalykas, kuris normaliai veikia)
* |Gal sukurti priesa ir ginklus for testing| (The box is moving and can be destroyed, fix physics)
* |Reikia sukurti plane ir terrain, new skybox| (Pasirinkau random assets, veliau reiks pakeisti gal net midgame, dont know how, bet global light galima rotatint,simuliuojant laika)
* |Pasinaudoti Unity asset store| (Atsisiunciau kelis assetus, looks pretty)
* |Dar pagerinti movement, kad player neuzsistuckintu ant sienu, laiptai veiktu, gravitacija geriau veiktu|(padidintas drag ir acc, bet charakteris visad krenta 10 greiciu kai neliecia zemes, pasirodo tai sutaise dauguma problemu)
* |Sukurti veikianti crafting menu zaidejui|
* |Fix UI code opening|
* |Debug langas|(tereik komandu)
* |Issiaiskinti ta keista camera bug, gali prirekti rewritinti visa camera controller kad tai atrasi|(padariau kazka, veliau gal reiks camera interpoliation (spejimas kad ant lag spike engine toliau rotatina inputa))
* |Setting menu| (Yra meniu bet nera settingu)
* |Pabandyti subuildinti| (Suveike, bet zaidimas kolkas garbage kad kazka ten buildinti)
* Pradeti daryti gameplay, reikia kokiu strukturu ir kazkokio budo zaidejui gauti itemu
* Biome system
* Geresne procedural objektu kurimas
* Need better models for buildables + figure out how the system would work
* Need to add lighting, sounds, particle effects
* Prideti multiplayer
* Reikia zaidejo modelio
* Fix animation of swinging, its decent but will need to be fixed one day
* Refacture code for gods sake (never)
## Things of note

* Pakeiciau canvas size i not constant, del to migtukai neveike, reikia gameobject button component perkelti i apacia del kazkokio buggo
* Friction veikia keistai, charakteri veikia jo collider friction, zemes friction ir player drag.
* Jei kamera arti objektu ir ji clipinasi, pakeisk fokusa i mazesni objekta su F
## Idea 

Principas - zaidimas, kuris tures lootinimo gameplay and base defense, kaip 7dtd bet veikianti

Gal reiketu prideti multiplayer combat

Gal tiesiog daryti savo shadow land idea?

Reiketu paprasyti Serpetausko pagalbos, gal jis pades

Reik nepamirsti kad ispradziu reikia daryti mvp, o poto buti perfectionistu

1 - plaktukas/flamethrover

2 - scythe/aoe effect left / black flame

3 - pickaxe boomerang


## Item id list:
* 0 - empty
* 1 - health pot
* 2 - gun
* 3 - placable wall
* 4 - hammer
* 5 - wood
* 6 - stone

Decided to make the game around 2024-08-XX(start of month). Decided to log at 2024-09-26.
## 2024 log:

### 09-26:
* Sutvarkytas storage funkcionalumas. Anksciau storage buvo universal, dabar kiekvienas gameobject turi savo inventoriu
### 09-27:
* Sukurtas Crafting UI, Pertvarkyta, kad UI manager valdytu UI, patvarkytos kelios vietos kode
### 10-02:
* Sekiau tutorial del pseudorandom generated terrain, padariau iki colors
### 10-03:
* Panaikinau nereikalinga scripta, sudejau scriptus i skirtingus folderius, daugiau darbo i procedural generation
### 10-04:
* Visa ryta vel dirbau, padariau iki ep 11.
### 10-05:
* Daugiau dirbau su procedural generation
### 10-07:
* Pabaigtas terrain generation tiek, kiek tutorial yra, very hapi.
### 10-08:
* Mazi pakeitimai, bandziau rewritinti camera controls, kad butu maziau buggy, kazkiek padejo bet turbut ateityje reiks naudoti kazkoki interpolation.
### 10-09:
* Pagaliau paflexinau laurynui savo terrain, jo zodziai "Naudojai noise map?", jautesi gerai kai viskas pastatyta ant to noise map. Also pats pridejau fixed map size, nebuvo labai sunku, tik confusing
### 10-11:
* Galvojau pradeti biome creation, have no idea what i am doing with this
### 10-17:
* added gravity, added a debuging console, currently only for numbers, adding settings menu, also my project is 3GB while an old project is 300MB, this is getting chonkier
### 10-18:
* Added github, showed to pijus
### 11-06:
* Took a break, did something with console input
### 11-08:
* Seperated Input into a seperate file, added connsole writing and text, just needs the commands filled. Added main menu option to set seed, found some lighting glithes, thats a future problem
### 11-09:
* Added a poisson method to generate stuff apart for procedural Generation, added known bug section for me to track bugs and not get sidetracked
### 11-24:
* Turiu daug universitetiniu darbu, dabar turejau gera savaitgali, tai sutvarkiau, kad ant gero axis atsirastu random prefabs. Reikia dar sukurti raycastin vietoj kubu ir multiplyinti su kiekvienu random generated tile
### 11-26:
* Raycasting egzistuoja + gerai veikia su objekto kurimu, bet tiktais ant player tile, kurio yra zaidejas, needs more work
### 11-27:
* Finally i have made trees, taip pat sukuriau prefab generation settings scriptable object, kuris turetu man leisi patogiau keisti objektus, ne tik medi
### 12-11:
* Added rocks and added y rotations, refined debug console commands and added new functions: locking movement, creating items from input

### woho new year 2025
### 01-07:
* Resetinau pc i factory settings, instaliavau naujesne unity versija ir updatinau projekta is .22 i .55
### 01-08:
* Pasiziurejau i AI making, got confused
### 01-16:
* Sharpened some features, tried adding feature for chunks to load seperate navmeshes that would need to be linked later but ran into issues of how to pass data
### 01-18:
* Stuck on this stupid navmesh garbo
### 02-04:
* With new vigor from 2025 LT gamejam, i decided to fix some very complicated stuff, limited map and stuff to make generating map kinda work, but need a loading screen or stuff like player camera will get seperated
* Still need to add a navmesh, after the map has been cooked, but for that i need to figure out what to do with LOD meshes, either just make it unoptimised and dont have LOD or generate both meshes, and cook only with the first main one
### 02-12:
* Mokinausi naudoti blender, pasimokinau is donut guy, susikuriau bandage model ir pagaliau pradedu suprasti kaip texturas exportinti
### 02-15:
* NavMesh sekmingai susikuria, kai pasileidzia zaidimas
### 04-13:
* Got a job a month ago (03-04), so progress is going to be slowed, especialy because i will get confused through different programming languages
* Started implementing a health system
### 06-20:
* Updated to unity 6.1
### 06-21:
* Started playing around with armatures of a slime enemy
### 06-22:
* Created a few animations in blender and imported to unity, its not the best thing but i am learning.... slowly
### 09-06:
* Did a lot of refactoring, Inventory previously was atachted to a worldwide game object but now it is a part of the player
### 09-07:
* More refactoring, i am also thinking of simplifining readme, because i probably should just track everything in github
## Known Bugs
* Camera rotates from body on lag spike
* Camera sensitivity changes on big play, resolution problem?
* Lighting issues on scene switch
* navMeshIssues - susikuriant kartais atsiranda iskirpimai meshe, greiciausiai sukeliami objektu kaip medziai
* No AI
* Gun is not equipable
