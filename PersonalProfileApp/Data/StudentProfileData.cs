using PersonalProfileApp.Models;

namespace PersonalProfileApp.Data;

// Жеке мәліметтердің бәрін тек осы файлда өзгертіңіз.
public static class StudentProfileData
{
    public static StudentProfile Create()
    {
        return new StudentProfile
        {
            FullName = "Тлекұлы Асыл",
            FirstName = "Асыл",
            Initials = "АТ",
            Age = 20,
            University = "Абай атындағы университет",
            Specialty = "ИСК",
            Group = "ИСК242",
            ShortBio = "Абай атындағы университеттің студентімін. Бағдарламалауды үйреніп, ғылымға деген қызығушылығымды шағын жобалармен ұштастырып жүрмін.",
            Biography = "Мен — Тлекұлы Асыл. Жасым 20-да. Абай атындағы университетте ИСК мамандығы бойынша, ИСК242 тобында оқимын.\n\nМаған астрономия, биология, химия және информатика ұнайды. Әлемнің қалай құрылғанын түсіну мен кодтың қалай жұмыс істейтінін зерттеу мен үшін бір-біріне жақын: екеуінде де сұрақ қойып, тәжірибе жасап, жаңа нәрсе үйренесің.\n\nҚазір бағдарламалау негіздерін меңгеріп, Python, PHP / Laravel және C# / ASP.NET Core MVC бағыттарын үйреніп жүрмін. Оқу жобалары арқылы теорияны практикада байқап, түсінікті әрі пайдалы қолданбалар жасауды үйренгім келеді.",
            EducationDetails = "ИСК мамандығы бойынша білім алып жүрмін. Оқудағы негізгі мақсатым — бағдарламалау негіздерін түсініп, үйренгенімді практикалық тапсырмаларда қолдану.",
            Skills = new List<string>
            {
                "Python",
                "PHP / Laravel",
                "C# / .NET",
                "HTML / CSS",
                "JavaScript",
                "Git / GitHub"
            },
            FavoriteSubjects = new List<string>
            {
                "Астрономия", "Биология", "Химия", "Информатика"
            },
            Email = "yhayperbro@gmail.com",
            GitHubUrl = "https://github.com/CabinetCkate",

            // Осы тапсырмада жасалған нақты жоба. Басқа жобаларыңызды осында қосыңыз.
            Projects = new List<StudentProject>
            {
                new StudentProject
                {
                    Title = "PersonalProfileApp",
                    Description = "Студенттің жеке визиткасы: басты бет, өмірбаян және оқу жобалары. Деректер C# моделінен strongly typed Razor View-ларға беріледі.",
                    Technologies = new List<string>
                    {
                        "C#", "ASP.NET Core MVC", ".NET 8", "Razor", "CSS"
                    },
                    RepositoryUrl = "https://github.com/CabinetCkate/PersonalProfileApp"
                },
                // Ашық репозиторий 2026-11-01 күні тексерілді.
                // pacman.html Dale Harvey Pacman үлгісінің ресурстарына сілтейді.
                new StudentProject
                {
                    Title = "Pacman — браузерлік оқу үлгісі",
                    Description = "GitHub репозиторийімдегі HTML, CSS және JavaScript арқылы жасалған Pacman ойынының үлгісі. Canvas-та кейіпкерді салу, пернетақтамен басқару және ойын циклінің жұмысын қарастыруға болады. Код Dale Harvey Pacman үлгісіне негізделген.",
                    Technologies = new List<string>
                    {
                        "HTML", "CSS", "JavaScript", "Canvas"
                    },
                    RepositoryUrl = "https://github.com/CabinetCkate/Pacman"
                }
            }
        };
    }
}
