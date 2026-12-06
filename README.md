# UserRegistrationMVC

## 1. Жоба туралы

ASP.NET Core MVC және Identity негізінде жасалған пайдаланушыларды тіркеу және басқару жүйесі.

## 2. Технологиялар

- C#
- ASP.NET Core MVC (.NET 10)
- ASP.NET Core Identity
- Entity Framework Core
- Microsoft SQL Server LocalDB
- Bootstrap
- Git және GitHub
- Internet Information Services (IIS)

## 3. Мүмкіндіктері

- Пайдаланушыны тіркеу
- Жүйеге кіру және шығу
- Email және құпиясөзді тексеру
- Қайталанатын Email-ді анықтау
- Student және Admin рөлдері
- Студенттер тізімін көрсету
- Admin арқылы пайдаланушыны өшіру

## 4. Жүйелік талаптар

- Windows
- .NET 10 SDK
- SQL Server LocalDB
- Entity Framework Core CLI
- Visual Studio немесе Visual Studio Code
- IIS
- .NET 10 Hosting Bundle

## 5. Орнату

```powershell
git clone https://github.com/erzhigitsaparov1-arch/UserRegistrationMVC.git
cd UserRegistrationMVC
dotnet restore
dotnet build
```

## 6. Дерекқорды конфигурациялау

Development режимінде қосылу жолы User Secrets арқылы сақталады.

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=UserRegistrationDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Миграцияларды қолдану:

```powershell
dotnet ef database update
```

## 7. Жобаны іске қосу

```powershell
dotnet run
```

Браузерде:

http://localhost:5010

## 8. Қауіпсіздік

- ASP.NET Core Identity қолданылады.
- Құпиясөздер хэштеліп сақталады.
- Құпиясөз кемінде 8 таңбадан тұрады.
- Авторизация және аутентификация қолданылады.
- Admin және Student рөлдері ажыратылған.
- CSRF қорғанысы қолданылады.
- Production режимінде ExceptionHandler және HSTS бапталған.
- HTTPS Redirection бапталған.
- Нақты құпия деректер ағымдағы GitHub конфигурация файлдарында сақталмайды.
- Development режимінде User Secrets қолданылады.
- Production режимінде Environment Variables қолданылады.
- IIS аккаунтына қажетті дерекқор рұқсаттары берілген.
- IIS сайты жергілікті IP мекенжайымен шектелген.

## 9. Функционалдық тестілеу

| № | Тест сценарийі | Нәтиже |
|---|---|---|
| 1 | Бос өрістермен тіркелу | PASS |
| 2 | Қате Email форматы | PASS |
| 3 | Қысқа құпиясөз | PASS |
| 4 | Құпиясөздердің сәйкес келмеуі | PASS |
| 5 | Қайталанатын Email | PASS |
| 6 | Жаңа пайдаланушыны тіркеу | PASS |
| 7 | Дұрыс құпиясөзбен кіру | PASS |
| 8 | Қате құпиясөзбен кіру | PASS |
| 9 | Жүйеден шығу | PASS |
| 10 | Авторизациясыз студенттер тізіміне кіру | PASS |
| 11 | Студенттер тізімін ашу | PASS |
| 12 | Student рөлінде өшіру батырмасын жасыру | PASS |
| 13 | Сервердегі Admin рөлінің шектеуі | Code Review |
| 14 | Admin арқылы тест студентін өшіру | PASS |

### Тестілеу қорытындысы

- Жалпы тексеріс саны: 14
- Сәтті функционалдық тест: 13
- Кодтық тексеріс: 1
- Сәтсіз қалған функционалдық тест: 0

## 10. Анықталған және түзетілген қателер

### Bug 1. Қазақша валидация хабарламалары

Мәселе:

Қазақша қате хабарламалары дұрыс көрсетілмеді.

Шешімі:

RegisterViewModel.cs файлындағы мәтіндер түзетілді.

Нәтиже:

Валидация хабарламалары қазақ тілінде дұрыс көрсетіледі.

### Bug 2. Қайталанатын Email

Мәселе:

Қайталанатын Email арқылы тіркелу кезінде сервер қатесі байқалды.

Шешімі:

AccountController.cs файлына Email-ді алдын ала тексеру, Identity және SQL Server қателерін өңдеу қосылды.

Нәтиже:

«Бұл Email бұрын тіркелген» деген хабарлама көрсетіледі. Қайта тестілеу сәтті өтті.

### Қосымша жақсартулар

- Артық RegisterViewModel файлы жойылды.
- Production конфигурациясы реттелді.
- Құпия деректер конфигурация файлынан алынды.
- IIS жариялау конфигурациясы бапталды.

## 11. Development және Production

Development режимі:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run
```

Production режимі:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=UserRegistrationDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

## 12. Release нұсқасын дайындау

```powershell
dotnet publish -c Release -o ./publish
```

Жарияланған жобаны іске қосу:

```powershell
dotnet .\publish\UserRegistrationMVC.dll
```

Жергілікті Production мекенжайы:

http://localhost:5000

Release нұсқасы сәтті дайындалды. Соңғы өзгерістерден кейін Production режимінде қайта тексерілді.

Жоба IIS серверінде де сәтті іске қосылды.

## 13. Дерекқордың резервтік көшірмесі

### Резервтік көшірме жасау және миграция жоспары

1. SQL Server дерекқорын тексеру.
2. BACKUP DATABASE командасын орындау.
3. .bak файлын қауіпсіз жерде сақтау.
4. Резервтік көшірменің жарамдылығын тексеру.
5. Қажетті миграцияларды қолдану.
6. Жүйенің жұмысын қайта тексеру.
7. Қате болған жағдайда резервтік көшірмеден қалпына келтіру.

### Резервтік көшірме жасау

```powershell
New-Item -ItemType Directory -Force -Path "C:\Users\1\DatabaseBackup"
```

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d master -E -b -Q "BACKUP DATABASE [UserRegistrationDB] TO DISK = N'C:\Users\1\DatabaseBackup\UserRegistrationDB.bak' WITH INIT, CHECKSUM, STATS = 10;"
```

### Резервтік көшірмені тексеру

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d master -E -b -Q "RESTORE VERIFYONLY FROM DISK = N'C:\Users\1\DatabaseBackup\UserRegistrationDB.bak' WITH CHECKSUM;"
```

### Орындалу нәтижесі

- Дерекқор: UserRegistrationDB
- Файл: UserRegistrationDB.bak
- Жасалған күні: 03.12.2026
- Файл көлемі: 4 050 944 байт
- Резервтік көшірме сәтті жасалды.
- RESTORE VERIFYONLY арқылы жарамдылығы расталды.
- Нақты қалпына келтіру операциясы орындалған жоқ.

Резервтік көшірме GitHub репозиторийінен тыс сақталады.

## 14. Тест аккаунттары

Жергілікті тестілеуде қолданылған аккаунттар:

- Student: student2026test@example.com
- Admin: admin2026test@example.com
- IIS Test: iistest2026@example.com

Student тест аккаунты Admin арқылы өшіру тестінде жойылды.

Admin рөлі жергілікті дерекқорда тағайындалды.

IIS Test аккаунты IIS арқылы тіркелу тестінде сәтті құрылды.

Құпиясөздер репозиторийде жарияланбайды.

## 15. IIS серверіне жариялау

Жоба жергілікті Internet Information Services серверіне сәтті жарияланды.

### Сервер параметрлері

| Параметр | Мәні |
|---|---|
| Website | UserRegistrationMVC |
| Application Pool | UserRegistrationMVC |
| Hosting Bundle | .NET 10.0.15 |
| Hosting Model | InProcess |
| Environment | Production |
| IP | 127.0.0.1 |
| Port | 8080 |
| Identity | ApplicationPoolIdentity |
| Database | UserRegistrationDB |
| Shared LocalDB | UserRegistrationShared |

### Жоба мекенжайы

http://127.0.0.1:8080/

### Жариялау кезеңдері

1. Windows жүйесінде IIS компоненттері орнатылды.
2. .NET 10 Hosting Bundle орнатылды.
3. Release нұсқасы дайындалды.
4. IIS Website және Application Pool құрылды.
5. Application Pool үшін No Managed Code режимі таңдалды.
6. LocalDB ортақ пайдалануға ашылды.
7. IIS аккаунтына дерекқорды оқу және жазу рұқсаттары берілді.
8. web.config файлына Production параметрлері енгізілді.
9. Жоба файлдарына қажетті рұқсаттар берілді.
10. IP мекенжайы мен порт бапталды.
11. IIS арқылы сайт іске қосылды.
12. Функционалдық тексеру жүргізілді.

### LocalDB іске қосу

```powershell
sqllocaldb start MSSQLLocalDB
```

### Ортақ LocalDB қосылымын тексеру

```powershell
sqlcmd -S "(localdb)\.\UserRegistrationShared" -d UserRegistrationDB -E -b -Q "SELECT DB_NAME() AS DatabaseName;"
```

### IIS Application Pool қайта іске қосу

Әкімші PowerShell терезесінде:

```powershell
Import-Module WebAdministration
Restart-WebAppPool -Name "UserRegistrationMVC"
```

## 16. Жариялау кезінде түзетілген қателер

### HTTP Error 500.19

Мәселе:

web.config файлының XML форматы дұрыс болмады.

Шешімі:

XML декларациясының алдындағы артық бос жол жойылып, файл форматы түзетілді.

Нәтиже:

IIS конфигурацияны дұрыс оқыды.

### HTTP Error 500.30

Мәселе:

ASP.NET Core қосымшасы SQL Server LocalDB дерекқорына қосыла алмады.

Шешімі:

- Windows оқиғалар журналы тексерілді.
- LocalDB іске қосылды.
- Ортақ дерекқор қосылымы тексерілді.
- Application Pool әкімші құқықтарымен қайта іске қосылды.

Нәтиже:

Жоба IIS серверінде сәтті іске қосылды.

## 17. IIS функционалдық тестілеу нәтижелері

| № | Тест сценарийі | Нәтиже |
|---|---|---|
| 1 | Басты бетті ашу | PASS |
| 2 | Admin аккаунтына кіру | PASS |
| 3 | SQL Server дерекқорына қосылу | PASS |
| 4 | Студенттер тізімін көрсету | PASS |
| 5 | Admin басқару батырмаларын көрсету | PASS |
| 6 | Жаңа пайдаланушыны тіркеу | PASS |

### Тестілеу қорытындысы

- Жалпы IIS тексерісі: 6
- Сәтті тексеріс: 6
- Сәтсіз тексеріс: 0

IIS арқылы пайдаланушыны тіркеу, жүйеге кіру және дерекқордан мәліметтерді алу сәтті тексерілді.

## 18. GitHub

Жобаның бастапқы коды:

https://github.com/erzhigitsaparov1-arch/UserRegistrationMVC

## 19. Қорытынды

Пайдаланушыларды тіркеу және басқару жүйесі сәтті әзірленді.

Жобаны орындау барысында:

- 13 функционалдық тест сәтті орындалды.
- 1 кодтық тексеріс жүргізілді.
- 2 бағдарламалық қате түзетілді.
- 2 жариялау қатесі шешілді.
- Development және Production конфигурациялары бапталды.
- Қауіпсіздік механизмдері енгізілді.
- Дерекқордың резервтік көшірмесі жасалып, тексерілді.
- Release нұсқасы дайындалып, тексерілді.
- IIS серверіне жариялау аяқталды.
- IIS арқылы 6 тексеріс сәтті орындалды.

Жоба жергілікті қорғауға дайын.

### Шектеулер

IIS жариялауы жергілікті HTTP режимінде орындалды. HTTPS қосылымы және сыртқы интернет арқылы қолжетімділік тексерілген жоқ.

LocalDB оқу жобасы үшін қолданылды. Нақты өндірістік ортада SQL Server қызметін және HTTPS сертификатын пайдалану ұсынылады.

## 20. Автор

**Сапар Ержігіт**

2026 жыл
## 6-апта. Іздеу, пагинация және қауіпсіз файл жүктеу

### Орындалған жұмыстар

- Student моделі және ProfileImagePath қасиеті.
- Entity Framework Core миграциясы.
- Аты, тегі және мамандығы бойынша іздеу.
- Әр бетте 5 студент көрсететін пагинация.
- Бет ауысқанда іздеу параметрін сақтау.
- Студент қосу және аватар жүктеу.
- JPG, JPEG және PNG форматтарын тексеру.
- Файл өлшемін 2 МБ-қа дейін шектеу.
- Файл сигнатурасын тексеру.
- GUID арқылы бірегей файл атауын жасау.
- Admin және Student рөлдік рұқсаттары.

### Жобаны іске қосу

    dotnet restore
    dotnet ef database update
    dotnet build
    dotnet run

### Тестілеу нәтижелері

- Студент қосу: Passed
- Аватар жүктеу: Passed
- Іздеу: Passed
- Бос іздеу нәтижесі: Passed
- Пагинация: Passed
- Іздеу параметрін сақтау: Passed
- PDF файлын қабылдамау: Passed
- 2 МБ шектеуі: Passed
- Рөлдік рұқсаттар: Passed

### Техникалық мәселе және шешімі

ReadAtLeastAsync әдісіндегі параметр атауына байланысты
CS1739 қатесі пайда болды. Позициялық параметр қолдану
арқылы қате түзетілді.

### Қауіпсіздік

Жүктелген суреттер wwwroot/uploads папкасында сақталады.
Бұл папка .gitignore арқылы GitHub репозиторийінен шығарылған.
Суреттер веб-сервер арқылы ашық қолжетімді болуы мүмкін.
Файл сигнатурасын тексеру толық сурет декодтауын алмастырмайды.

