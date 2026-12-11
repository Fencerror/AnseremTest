# AnseremTest

Обрабатывает поля To, Copy письма: добавляет адреса из списка доменов, относящегося к указанному в письме адресу и не добавляет домены из списка исключений. 

В решении 3 проекта: бэк, фронт, тесты.
Архитектура обработки письма: контроллер -> сервис -> репозиторий, publisher.

## Стек

C#, .NET 9, ASP.NET Core Web API, HTML, CSS, JavaScript, xUnit.

## Запуск

Нужен .NET 9 SDK. Из корня решения запустить в двух терминалах:

API:

```sh
dotnet run --project AnseremTest/WebApi.csproj --launch-profile http
```

Фронт:

```sh
dotnet run --project WebApiFront/WebApiFront.csproj --launch-profile http
```

Открыть http://localhost:5095. 
API работает на http://localhost:5129.

## Тесты

```sh
dotnet test WebApiTests/WebApiTests.csproj
```
