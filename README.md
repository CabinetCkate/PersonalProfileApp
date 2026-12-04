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

6 скриншот `docs/screenshots/` қалтасында сақталған.

### 1. Бастапқы 1-бет

![1-бет](docs/screenshots/01-page-1.png)

Бірінші бетте 5 студент, аватарлардың бастапқы әріптік белгісі және «Келесі» сілтемесі көрсетілген.

### 2. Іздеу нәтижесі

![Іздеу](docs/screenshots/02-search-result.png)

«Информатика» іздеу сөзі енгізілген; іздеу өрісі мәнін сақтайды және бір ғана сәйкес студентті көрсетеді.

### 3. Бос іздеу нәтижесі

![Бос нәтиже](docs/screenshots/03-empty-result.png)

Табылмайтын іздеу сөзі үшін «Студент табылмады» хабарламасы және `Бет 1 / 1` көрсеткіші көрінеді.

### 4. Екінші бет

![2-бет](docs/screenshots/04-page-2.png)

Екінші бетте 6–10-шы студенттер және «Алдыңғы» сілтемесі шығады.

### 5. Дұрыс суретпен жүктеу

![Дұрыс аватар](docs/screenshots/05-valid-image.png)

Тестілеу студенті үшін PNG аватар жүктеліп, оның шаршыда көрсетуі және іздеу нәтижесі растаған.

### 6. Дұрыс емес кеңейтімнің қорғалған күйі

![Қате кеңейтім](docs/screenshots/06-invalid-extension.png)

`invalid-extension.txt` файлы суретке жатпайды және `.txt` кеңейтімі whitelist-те жоқ. Сондықтан бағдарламаның оны қабылдамай, `.jpg`, `.jpeg` немесе `.png` кеңейтімін сұрауы — күтілетін қауіпсіздік әрекеті, ал жүйелік қате емес.

Қосымша [таңдаудан бұрынғы скриншотта](docs/screenshots/06-invalid-extension-selected.png) файл енгізу өрісінде `invalid-extension.txt` нақты таңдалғаны көрінеді.

### 12. 2 MB шектеуі

![2 MB шектеуі](docs/screenshots/12-size-limit-selected.png)

`oversize.png` файл өлшемі 2 MB-тан асатын тест-файл болып, таңдалған күйі скриншотта көрінеді.

### 13. GIF кеңейтіміне жол бермеу

![GIF қатесі](docs/screenshots/13-gif-extension.png)

`sample.gif` таңдалғанда модель `.jpg`, `.jpeg` немесе `.png` whitelist бойынша қабылдаудан бас тартады. Бұл қате емес, орындау қауіпсіздігін қамтамасыз ететін күтілетін нәтиже.

### 14. Magic bytes тексерісі

![Magic bytes қатесі](docs/screenshots/14-magic-bytes.png)

`fake.png` PNG деп аталғанымен, мазмұны PNG сигнатурасына сәйкес келмейді; «Файлдың мазмұны PNG форматымен сәйкес емес» қатесі шығады.

### 10. Нақты JPEG суреті

![JPEG аватар](docs/screenshots/10-valid-jpeg-result.png)

`valid-jpeg.jpg` GUID атауымен сақталғаннан кейін тізімде JPEG аватар суреті `<img>` ретінде көрінеді.

### 11. Нақты PNG суреті

![PNG аватар](docs/screenshots/11-valid-png-result.png)

`valid-png.png` PNG сигнатурасын өткеннен кейін тізімде аватар суреті ретінде көрсетілген.

### 15. Edit арқылы суретті ауыстыру

![Edit суреттін ауыстыру](docs/screenshots/15-edit-before-save.png)

![Edit нәтижесі](docs/screenshots/15-edit-result.png)

Edit формасында жаңа PNG таңдалғаннан кейін Save басылғанда дерекқор жолы жаңарып, тізімде жаңа аватар көрінеді.
