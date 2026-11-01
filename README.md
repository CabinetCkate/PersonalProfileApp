# PersonalProfileApp

Жоба репозиторийі: [CabinetCkate/PersonalProfileApp](https://github.com/CabinetCkate/PersonalProfileApp).

.NET 8.0 және ASP.NET Core MVC негізіндегі қазақша студенттік визитка. Үш бетте де студенттің аты-жөні, университеті, мамандығы, тобы, дағдылары және байланыс бөлімі бар. Дерекқор, тіркелу, авторизация және сыртқы ақылы сервистер қолданылмайды. CSS пен favicon жобаның ішінде; сыртқы қаріп немесе CDN қажет емес.

Портфолио **Тлекұлы Асылға** бейімделген: 20 жас, Абай атындағы университет, ИСК мамандығы, ИСК242 тобы. Email: `yhayperbro@gmail.com`. GitHub: [CabinetCkate](https://github.com/CabinetCkate). Өмірбаян пайдаланушы берген мәліметтерге сүйеніп жазылған; туған жері, оқу курсы, жұмыс тәжірибесі және жетістіктер ойдан қосылған жоқ. Python, PHP / Laravel, C# / .NET, HTML / CSS, JavaScript және Git / GitHub үйреніп жүрген технологиялар ретінде көрсетілген.

## Жоба құрылымы

```text
PersonalProfileApp.sln
.gitignore
.editorconfig
README.md
docs/
└── VERIFICATION.md
PersonalProfileApp/
├── PersonalProfileApp.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Controllers/
│   └── InfoController.cs
├── Data/
│   └── StudentProfileData.cs
├── Models/
│   ├── StudentProfile.cs
│   └── StudentProject.cs
├── Properties/
│   └── launchSettings.json
├── Views/
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml
│   └── Info/
│       ├── Index.cshtml
│       ├── About.cshtml
│       └── Portfolio.cshtml
└── wwwroot/
    ├── favicon.svg
    ├── css/
    │   └── site.css
    └── js/
        └── site.js
```

## 1. Жеке мәліметтерді толтыру

**Тек `PersonalProfileApp/Data/StudentProfileData.cs` файлын өңдеңіз.** Ондағы `Create()` әдісі барлық бетке берілетін `StudentProfile` объектісін жасайды.

| Қасиет | Не жазылады? |
| --- | --- |
| `FullName` | Аты-жөніңіз |
| `FirstName`, `Initials`, `Age` | Басты беттегі есім, монограмма және жас |
| `University` | Университеттің атауы |
| `Specialty` және `Group` | Мамандығыңыз және тобыңыз |
| `ShortBio` | Өзіңіз туралы 2–3 сөйлем |
| `Biography` | Қысқаша өмірбаян |
| `EducationDetails` | Курс, оқу кезеңі, қызықты пәндер |
| `Skills` | Шын меңгерген немесе үйреніп жүрген дағдылар |
| `FavoriteSubjects` | Ұнайтын пәндер: астрономия, биология, химия, информатика |
| `Email` | Нақты email; бос болса, үлгі мәтін шығады |
| `GitHubUrl` | Өз GitHub профиліңіздің толық `https://github.com/...` URL-ы |
| `Projects` | Нақты оқу жобаларыңыздың тізімі |

Жеке мәліметтер толтырылған; кейін өзгерту үшін осы қасиеттерді өңдеңіз. `Age` туған күннен есептелмейді: жас өзгергенде оны осы файлда жаңартыңыз. Email мен URL-ды тырнақшалардың ішіне жазыңыз. Email-ға тек мекенжайдың өзін енгізіңіз, `mailto:` префиксін View автоматты қосады. Сілтемелерге толық `https://` URL енгізіңіз. Бос байланыс мәндері басылатын сілтемеге айналмайды.

`Projects` ішінде осы тапсырмада жасалған **PersonalProfileApp** бар. Оның `RepositoryUrl` мәніне нақты [GitHub репозиторийі](https://github.com/CabinetCkate/PersonalProfileApp) енгізілген.

Сондай-ақ нақты [Pacman репозиторийі](https://github.com/CabinetCkate/Pacman) қосылған. Оның `pacman.html` файлындағы код пен ресурстар Dale Harvey Pacman үлгісіне сілтейді, сондықтан портфолиода оқу үлгісі ретінде сипатталған. GitHub профиліндегі badge тізімі кәсіби меңгеру деңгейін растамайды: дағдылар тәжірибе пайызы немесе сертификат ретінде көрсетілмеген.

### Дизайн және анимация

Ақ фон мен көк акцент сақталған. Жеке «АТ» монограммасы астрономия тақырыбындағы орбитамен берілген. `wwwroot/css/site.css` файлында монограмманың ашылуы, батырмалардың hover/press әсері және браузер қолдаса, бет ауысуы бар. `wwwroot/js/site.js` бөлімдерді экранға кіргенде бір рет жұмсақ көрсетеді (`IntersectionObserver` + Web Animations API). Сыртқы JS кітапханасы қажет емес. JavaScript өшсе де барлық мәтін көрінеді және навигация жұмыс істейді. `prefers-reduced-motion: reduce` кезінде қозғалыс өшіріледі. Телефонда негізгі мазмұн визиткадан бұрын көрсетіледі.

Жаңа жоба қосу үшін тізімге тағы бір `new StudentProject { ... }` объектісін қосып, `Title`, `Description`, `Technologies`, `RepositoryUrl` мәндерін енгізіңіз. Жоба сілтемесі міндетті емес. Жобалар тізімін бос қалдырсаңыз, «Жобалар әлі қосылмаған» күйі көрсетіледі. Жалған жетістік немесе тәжірибе қоспаңыз.

Өзгерістен кейін қолданбаны қайта іске қосыңыз немесе `dotnet watch` қолданыңыз.

## 2. Visual Studio 2022-де ашу

1. Visual Studio Installer ішінде **ASP.NET and web development** workload-ын және **.NET 8 SDK** орнатыңыз. .NET 8 үшін Visual Studio 2022 **17.8 немесе одан жаңа** нұсқасы қажет; орнатылған SDK-ға сәйкес соңғы VS 2022 жаңартуын қолданған ыңғайлы. [Microsoft орнату нұсқаулығы](https://learn.microsoft.com/en-us/dotnet/core/install/windows).
2. **File → Open → Project/Solution** арқылы `PersonalProfileApp.sln` файлын ашыңыз.
3. Қажет болса, Solution Explorer-де `PersonalProfileApp` жобасын оң жақпен басып, **Set as Startup Project** таңдаңыз.
4. Жоғарғы іске қосу тізімінен **http** профилін таңдаңыз.
5. **Build → Build Solution** немесе `Ctrl+Shift+B` басыңыз.
6. `Ctrl+F5` — дебаггерсіз іске қосу, `F5` — дебаггермен іске қосу.
7. Браузерде `http://localhost:5080` ашылады. Басты бет — `Info/Index`.

Қаласаңыз, **https** профилін таңдаңыз: `https://localhost:7080`. Алғашқы рет жергілікті сертификатқа сенім беру керек болуы мүмкін:

```powershell
dotnet dev-certs https --trust
```

HTTP профиліне сертификат қажет емес. Әзірлеу кезінде HTTP профилі қарапайым іске қосу үшін берілген; Production ортасында код HTTPS redirect пен HSTS қолданады.

## 3. Терминал арқылы іске қосу

PowerShell немесе Terminal ашып, `.sln` тұрған бумаға өтіңіз. Осы workspace-та ол `C:\Users\user\Desktop\project`; жобаны басқа жерге көшірсеңіз, өз жолыңызды қолданыңыз.

```powershell
cd C:\Users\user\Desktop\project
dotnet --list-sdks
dotnet restore PersonalProfileApp.sln
dotnet build PersonalProfileApp.sln
dotnet run --project PersonalProfileApp/PersonalProfileApp.csproj --launch-profile http
```

`http://localhost:5080` мекенжайын ашыңыз. Тоқтату үшін терминалда `Ctrl+C` басыңыз. Егер порт бос болмаса, басқа портпен іске қосыңыз:

```powershell
dotnet run --project PersonalProfileApp/PersonalProfileApp.csproj --launch-profile http --urls http://localhost:5081
```

Код өзгерістерін автоматты бақылау:

```powershell
dotnet watch --project PersonalProfileApp/PersonalProfileApp.csproj run --launch-profile http
```

Жобаның `TargetFramework` мәні — `net8.0`. .NET 8 SDK және ASP.NET Core 8 runtime орнатылған орта ұсынылады. Жаңарақ SDK да net8.0 жобасын жинай алады, бірақ .NET 8 reference packs және іске қосуға ASP.NET Core 8 runtime керек. Сыртқы NuGet пакетіне тәуелділік жоқ; алғашқы restore кезінде жетіспейтін SDK reference packs үшін интернет қажет болуы мүмкін.

## 4. Маршруттар

| URL | Controller / Action | View және мазмұны |
| --- | --- | --- |
| `/` | `InfoController.Index()` | `Views/Info/Index.cshtml` — визитка, таныстыру |
| `/Info/Index` | `InfoController.Index()` | Басты бет |
| `/Info/About` | `InfoController.About()` | `Views/Info/About.cshtml` — өмірбаян, білім, дағдылар |
| `/Info/Portfolio` | `InfoController.Portfolio()` | `Views/Info/Portfolio.cshtml` — жобалар, сипаттамалар |

Мысалы, толық URL: `http://localhost:5080/Info/About`.

`Program.cs` ішіндегі `{controller=Info}/{action=Index}/{id?}` — conventional route. `controller` мен `action` көрсетілмесе, `Info` және `Index` алынады; `id?` — міндетті емес параметр, бұл жобада қолданылмайды. Tag Helper ең қысқа дұрыс URL-ды жасай алады: басты бетке сілтеме `/` болып шығуы қалыпты. Белсенді бет навигацияда көк түспен және `aria-current="page"` арқылы белгіленеді. [Microsoft routing құжаттамасы](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/routing?view=aspnetcore-8.0).

## 5. MVC-ді оқытушыға түсіндіру

**Model:** `StudentProfile` — студент мәліметтерінің C# класы. `StudentProject` — бір оқу жобасының моделі. `StudentProfileData.Create()` осы модельді бір жердегі мәліметтермен толтырады; базаға сұраныс жасамайды.

**Controller:** `InfoController` сұранысты қабылдайды. Мысалы, `About()` профильді алып, `return View(profile)` арқылы модельді View-ға жібереді. View атауы көрсетілмегендіктен, MVC Action атауына қарап `Views/Info/About.cshtml` файлын табады.

**View:** әр беттегі `@model StudentProfile` View-дың strongly typed екенін білдіреді. `@Model.FullName` C# объектісінің мәнін HTML-ға шығарады. Компиляция кезінде қасиет атаулары тексеріледі. Razor мәтіндік мәндерді HTML-encode етеді.

**Ортақ файлдар:** `_Layout.cshtml` — header, үш бетке навигация, студент визиткасы, дағдылар, байланыс және footer. `@RenderBody()` орнына таңдалған беттің мазмұны түседі. `_ViewStart.cshtml` осы Layout-ты барлық View-ға тағайындайды. `_ViewImports.cshtml` модель namespace-ін және `asp-controller`, `asp-action`, `asp-append-version` сияқты Tag Helper-лерді қосады.

**Program.cs:**

1. `WebApplication.CreateBuilder(args)` конфигурацияны, ортаны және логтауды дайындайды.
2. `AddControllersWithViews()` MVC сервистерін dependency injection контейнеріне тіркейді.
3. `builder.Build()` қолданбаны құрады.
4. Development ортасында `UseDeveloperExceptionPage()` қатені диагностикалауға көмектеседі; басқа ортада `UseExceptionHandler()` жалпы қате мәтінін қайтарады. Production үшін HSTS және HTTPS redirect қосылған.
5. `UseStaticFiles()` `wwwroot` ішіндегі CSS пен favicon-ды береді.
6. `UseRouting()` URL-ға сәйкес endpoint таңдауды іске қосады.
7. `MapControllerRoute()` әдепкі Controller/Action маршрутын анықтайды.
8. `app.Run()` HTTP серверін іске қосып, сұраныстарды қабылдайды.

Сұраныс жолы: **браузер → routing → InfoController.About → StudentProfileData → StudentProfile → About.cshtml + Layout → HTML жауап**. [Microsoft MVC түсіндірмесі](https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-8.0).

Оқытушыға қысқа жауап: «Мен .NET 8 MVC жобасын жасадым. Барлық мәлімет бір C# файлында. Контроллерде үш Action бар, олар StudentProfile моделін Razor View-ларға береді. Ортақ Layout үш бетте де визитканы көрсетеді. Басты маршрут Info/Index-ке бағытталған».

## 6. Тексеру

Жинау:

```powershell
dotnet build PersonalProfileApp.sln
```

Қолданба жұмыс істеп тұрғанда екінші PowerShell терезесінде маршруттарды тексеріңіз:

```powershell
$paths = '/', '/Info/Index', '/Info/About', '/Info/Portfolio'
foreach ($path in $paths) {
    $response = Invoke-WebRequest -Uri ("http://localhost:5080" + $path) -UseBasicParsing
    "{0}: HTTP {1}" -f $path, $response.StatusCode
}
```

Барлығында `HTTP 200` күтіледі. Браузерде навигацияны, батырмаларды, белсенді бетті және телефондағы орналасуды тексеріңіз. Нақты email мен GitHub сілтемелері толтырылған; email клиенті мен сыртқы GitHub бетінің ашылуын қолмен тексеруге болады. Бос мәндер кезінде байланыс бөлімі тек толтыруға арналған мәтін көрсетеді. Осы ортадағы тексеру нәтижелері [docs/VERIFICATION.md](docs/VERIFICATION.md) файлында берілген.

## 7. GitHub-қа жүктеу

Осы жоба үшін `CabinetCkate/PersonalProfileApp` репозиторийі дайын. Жобаны басқа компьютерге алу:

```powershell
git clone https://github.com/CabinetCkate/PersonalProfileApp.git
cd PersonalProfileApp
dotnet run --project PersonalProfileApp --launch-profile http
```

Өзгерістерді кейін жүктеу үшін `git add .`, `git commit -m "Update portfolio"` және `git push` орындаңыз. Төмендегі бастапқы баптау командалары жаңа репозиторий жасаған кездегі нұсқаулық ретінде сақталған; дайын репозиторийде оларды қайта орындау қажет емес.

Алдымен жеке мәліметтерді толтырыңыз. GitHub-та **PersonalProfileApp** атты бос репозиторий жасаңыз. Жергілікті README мен `.gitignore` дайын болғандықтан, GitHub-та оларды автоматты қоспай бастаған ыңғайлы.

`.sln` тұрған бумада командаларды орындаңыз. Сілтеме `CabinetCkate` профиліне бейімделген; GitHub-та `PersonalProfileApp` репозиторийін алдымен өзіңіз жасаңыз:

```powershell
git init
git add .
git status
git commit -m "Create PersonalProfileApp MVC student portfolio"
git branch -M main
git remote add origin https://github.com/CabinetCkate/PersonalProfileApp.git
git push -u origin main
```

`git status` арқылы `bin`, `obj`, `.vs` және жеке құпия файлдар commit-ке кірмегенін қарап шығыңыз. `.gitignore` оларды жаңа репозиторийде елемейді. Репозиторий бұрыннан бар және `origin` бұрын бапталған болса, `git remote -v` тексеріп, `remote add` қадамын қайталамаңыз. Push кезінде GitHub кіруді сұрауы мүмкін.

Профильдің `GitHubUrl` және PersonalProfileApp жобасының `RepositoryUrl` мәндері толтырылған. Кейін жеке мәліметтер өзгерсе:

```powershell
git add PersonalProfileApp/Data/StudentProfileData.cs
git commit -m "Add profile and repository links"
git push
```

## 8. Google Classroom-ға тапсыру

Тапсырманың **Add or create → Link** бөліміне репозиторийдің негізгі сілтемесін қойыңыз:

```text
https://github.com/CabinetCkate/PersonalProfileApp
```

Classroom-ға жоғарыдағы репозиторий сілтемесін тіркеңіз. `localhost` сілтемесін тапсырмаңыз: оны тек өз компьютеріңіз аша алады. Репозиторий ашық, сондықтан оқытушы сілтеме арқылы кіре алады. Classroom-да тіркегеннен кейін **Turn in / Тапсыру** батырмасын өзіңіз басыңыз.

GitHub Pages ASP.NET Core серверін іске қоспайды. Бұл тапсырма үшін репозиторий сілтемесін тапсыру жеткілікті, егер оқытушы бөлек жарияланған сайт сұрамаса.

**Google Classroom-ға тапсыру автоматты орындалмайды; репозиторий сілтемесін өзіңіз тіркеңіз.**
