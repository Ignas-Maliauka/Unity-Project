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

## Known Bugs
* Camera rotates from body on lag spike
* Camera sensitivity changes on big play, resolution problem?
* Lighting issues on scene switch
* navMeshIssues - susikuriant kartais atsiranda iskirpimai meshe, greiciausiai sukeliami objektu kaip medziai
* No AI
* Gun is not equipable
