# 16. Usuń nieużywany StbImageSharp z Editora

- **Tag:** `delete`
- **Ścieżki:** `Editor/Editor.csproj`
- **Szacowany cut:** zbędny PackageReference (pakiet zostaje w Engine)
- **Źródło:** ponytail-audit na branchu `perf-impr`

## Finding

`StbImageSharp` jest używany w `Engine/Platform/OpenGL/TextureFileDecoder.cs`. `Editor/Editor.csproj` też go referencjonuje, ale żaden plik Editora nie importuje `StbImageSharp`. Editor dostaje dekoder przez Engine.

## Prompt do fixa

Skopiuj cały blok poniżej i wklej go jako zadanie dla agenta, który ma zrobić fix.

```text
## Wspólne zasady dla agenta wykonującego fix

- Repo: GameEngine (C# / .NET 10). Branch bazowy: `perf-impr`.
- Zrób **tylko ten jeden finding**. Nie ruszaj pozostałych punktów z audytu.
- Najpierw przeczytaj wskazane pliki i zrób grep callerów. Potem najmniejszy działający diff.
- Nie dodawaj nowych abstrakcji, pakietów ani warstw „na przyszłość”.
- Zachowanie runtime ma zostać takie samo, chyba że finding wprost usuwa martwy kod.
- Zaktualizuj testy i docs, które po zmianie kłamią.
- Zbuduj i uruchom testy, które ta zmiana może zepsuć.
- Nie commituj sekretów. Nie ruszaj `bin/`, `obj/`, `artifacts/`.

## Finding
`delete:` zbędny `StbImageSharp` w Editor. Replacement: dekodowanie zostaje w Engine.

## Cel
Usuń martwy PackageReference z Editora. Ładowanie tekstur bez zmian.

## Zakres
1. Grep `StbImage` / `ImageResult` w `Editor/`.
2. Usuń pakiet tylko z `Editor/Editor.csproj`.
3. Zostaw pakiet w `Engine/Engine.csproj`.

## Weryfikacja
- `dotnet build Editor/Editor.csproj`
- grep `StbImageSharp` w `Editor/` = 0

## Gotowe gdy
Editor buduje się bez własnej referencji StbImageSharp.
```

