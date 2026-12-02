# PersonalProfileApp

## Сипаттамасы

PersonalProfileApp - ASP.NET Core MVC негізіндегі студенттерді басқару үлгісі. Жоба студентті іздеу және беттерге бөлу, CRUD операциялары және қауіпсіз аватар жүктеу мүмкіндігін көрсетеді.

## Талаптар

- Windows 10/11
- .NET 8 SDK
- SQLite
- Visual Studio 2022 немесе VS Code
- EF Core CLI: `dotnet tool install --global dotnet-ef`

## Клондау

```powershell
git clone https://github.com/CabinetCkate/PersonalProfileApp.git
cd PersonalProfileApp
```

## Connection string

`PersonalProfileApp/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=PersonalProfileApp.db"
  }
}
```

## Миграцияны қолдану

Жобадан немесе solution каталогынан:

```powershell
dotnet ef migrations add AddProfileImagePath --project PersonalProfileApp --startup-project PersonalProfileApp
dotnet ef database update --project PersonalProfileApp --startup-project PersonalProfileApp
```

Егер миграция қалтасы бар болса, жаңарту үшін тек соңғы команданы орындаңыз.

## Іске қосу

```powershell
dotnet restore
dotnet run --project PersonalProfileApp
```

Браузерде іске қосу кезінде көрсетілген URL мекенжайын ашыңыз.

## Функциялар

- FirstName, LastName және Specialty өрістері бойынша іздеу
- Іздеу мәтінін Trim және бос іздеуді өңдеу
- 5 жазбадан тұратын пагинация
- Студент қосу, көру, өзгерту және өшіру
- JPEG/PNG аватарларын жүктеу
- Сурет түрі, өлшемі және magic bytes тексерісі
- Аватар жоқ жағдайда FirstName/LastName алғашқы әріптерінен белгіше
- Seed арқылы кемінде 12 тест студенті

## Тест және рефлексия

Қолмен тексеру сценарийлері, бақылау тесті жауаптары, рефлексия және күтілетін нәтижелер [docs/VERIFICATION.md](docs/VERIFICATION.md) файлында келтірілген.

## Скриншоттар

6 скриншот `docs/screenshots/` қалтасында сақталған:

1. `01-page-1.png` — 1-бет
2. `02-search-result.png` — іздеу нәтижесі
3. `03-empty-result.png` — бос нәтиже
4. `04-page-2.png` — 2-бет
5. `05-valid-image.png` — дұрыс сурет
6. `06-invalid-extension.png` — дұрыс емес кеңейтім қатесі
