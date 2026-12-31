![Room 07 — ruch gracza i modele 3D do Unity 6](Gallery/Room07.svg)

<p align="center">
  <a href="#start">Szybki start</a> ·
  <a href="#ruch">Sterowanie</a> ·
  <a href="#modele">Galeria modeli</a> ·
  <a href="#licencje">Licencje</a> ·
  <a href="https://github.com/michalakolek469-cell/Room07-Unity/releases/tag/v1.0.0">Wydanie 1.0.0</a>
</p>

**Room 07** to gotowy gracz z kamerą pierwszoosobową i cztery modele z Blendera. Możesz zacząć od samego [prefabu gracza](Scripts/Room07Player.prefab) albo pobrać [modele FBX](Models) do własnej sceny.

<a id="start"></a>
## Pierwszy spacer po scenie

1. Otwórz projekt 3D w Unity 6. W **Package Manager** zainstaluj **Input System**. W ustawieniach **Player → Active Input Handling** wybierz **Input System Package (New)** lub **Both**.
2. Pobierz [ZIP wydania](https://github.com/michalakolek469-cell/Room07-Unity/archive/refs/tags/v1.0.0.zip). Skopiuj folder `Scripts` razem z plikami `.meta` do `Assets/Room07/`.
3. Dodaj do sceny **3D Object → Plane** w punkcie `(0, 0, 0)`. Wyłącz domyślną kamerę sceny. Prefab ma własną kamerę i komponent `AudioListener`.
4. Przeciągnij **Room07Player** na scenę i ustaw pozycję `(0, 0.05, 0)`. Włącz **Play** i kliknij widok **Game**.

> Chcesz sprawdzić, czy ruch po skosie działa poprawnie? Przytrzymaj **W**, a potem dodaj **D**. Gracz zmieni kierunek i zachowa prędkość marszu.

<a id="ruch"></a>
## Sterowanie

| Klawisze | Działanie |
| --- | --- |
| <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> | Ruch względem kierunku patrzenia |
| <kbd>Shift</kbd> | Sprint |
| <kbd>Spacja</kbd> | Skok |
| Mysz | Obrót i rozglądanie się |
| <kbd>Esc</kbd> / kliknięcie w **Game** | Zwolnienie / ponowne przechwycenie kursora |

### Co można dostroić

| Skrypt | Rola | Ustawienia startowe |
| --- | --- | --- |
| [Room07Player.cs](Scripts/Room07Player.cs) | Czyta klawiaturę i mysz, obsługuje kursor po zmianie okna. | Przechwytywanie kursora przy starcie |
| [Room07Motor.cs](Scripts/Room07Motor.cs) | Przesuwa `CharacterController`, obsługuje grawitację i skok. | Marsz 3,4 m/s · sprint 6,1 m/s · skok 1,15 m |
| [Room07Look.cs](Scripts/Room07Look.cs) | Obraca gracza w poziomie, a kamerę w pionie. | Czułość 0,09°/px · zakres ±85° |

**Skok przy krawędzi.** Parametr `Coyote Time` daje jeszcze 0,10 s na skok po zejściu z platformy. `Jump Buffer` zapamiętuje naciśnięcie spacji do 0,12 s przed lądowaniem. Obie wartości zmienisz w Inspectorze.

<a id="modele"></a>
## Galeria modeli

Skopiuj cały katalog [Models](Models) do `Assets/Room07/`, aby zachować powiązania tekstur i materiałów. Każdy model jest osobnym plikiem FBX. Trzy rekwizyty są statycznymi modelami do scen 3D.

### Marek

![Marek w turkusowej koszulce i jeansach z czterech stron](Gallery/Marek.png)

Postać w turkusowej koszulce i jeansach. Widoki z przodu, z obu profili i z tyłu pokazują sylwetkę oraz szwy ubrania. Szkielet ma **31 kości**, a plik zawiera osadzoną teksturę koloru 2048 × 2048. Animacje można dodać we własnym projekcie.

[**Marek.fbx**](Models/Marek.fbx) · 11 siatek · 49 244 trójkąty

### AK i MP5

![Dwa rekwizyty z Blendera. AK z drewnianymi elementami i matowoczarny MP5](Gallery/AK-MP5.png)

| Plik | Wykończenie | Trójkąty |
| --- | --- | ---: |
| [**AK.fbx**](Models/AK.fbx) | Ciepły rysunek słojów drewna, ciemna stal i jaśniejsze przetarcia na krawędziach. | 75 551 |
| [**MP5.fbx**](Models/MP5.fbx) | Matowe tworzywo i gładszy metal. Różnice połysku oddzielają od siebie ciemne powierzchnie. | 53 412 |

Oba modele mają po jednej siatce i po trzy tekstury 4096 × 4096. Dołączone materiały korzystają z **URP Lit**. W innym potoku renderowania przypisz mapy zgodnie z tabelą.

| Mapa | Dane | Import |
| --- | --- | --- |
| `BaseColor` | Kolor powierzchni | sRGB |
| `Normal` | Drobne nierówności | Normal map |
| `Surface` | R — metaliczność, G — okluzja, A — gładkość | Dane liniowe, sRGB wyłączone |

### Shotgun

![Rekwizyt z ciemnym metalem i drewnem o widocznych słojach](Gallery/Shotgun.png)

W tym modelu drobne żłobienia drewna kontrastują z gładkimi powierzchniami metalu. Dwie siatki mają łącznie 13 materiałów. Plik FBX zawiera dwie tekstury, więc można go obejrzeć osobno w Blenderze.

[**Shotgun.fbx**](Models/Shotgun.fbx) · 2 siatki · 59 676 trójkątów

## Sprawdzone środowisko

Unity 6.3 LTS · Input System 1.20.0 · Blender 5.3.1

W osobnym projekcie Unity sprawdzono prefab, kontakt z podłożem, marsz, ruch po skosie, sprint, skok z lądowaniem, ograniczenie obrotu kamery i import czterech FBX. Liczby trójkątów pochodzą z ponownego importu w Blenderze.

<a id="licencje"></a>
## Licencje

**Kod i prefab** są dostępne na [licencji MIT](LICENSE). **Modele, materiały, tekstury i grafiki** są dostępne na [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). [Gotowy podpis do napisów końcowych](CREDITS.md) zawiera autora, źródło i link do licencji.

