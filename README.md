# QuickLine

A simplistic queue-management system for use at campus canteen

## Description

This User UI is part of the QuickLine queue management system project

## Getting Started

 * To access Admin UI, run the separate QuickLine.AdminFrontend project
    * Add the following to QuickLine.Application.UserService constructor - RegisterUserAsync("admin@mail.com", "123", Roles.Admin).Wait();
    * This will create an admin account which is necessary to access the admin frontend
    * Launch the system with the following docker command
```
docker compose up --build
```
* Access http://localhost:5082/swagger and create a user using post/user with the following attributes

```
{
    "email":"user@gmail.com",
    "password":"user"
}
```
* This will create both a User and an Admin in the database - after that, you can safely remove RegisterUserAsync("admin@mail.com", "123", Roles.Admin).Wait(); from the constructor
* To acces User UI, run the [QuickLine user UI](https://github.com/Jessen1799/quicklinefrontenduser) project

## Authors

* [Mads Fink Krabbe](https://github.com/MFKrabbe)
* [Mikkel Skov Norinder](https://github.com/Mikkelno1)
* [Oliver Bräuner Jessen](https://github.com/Jessen1799) 

## Technology

* Docker  
* MongoDB - version 7
    

## Acknowledgments

Inspiration, code snippets, etc.
* [A simple README.md template](https://gist.github.com/DomPizzie/7a5ff55ffa9081f2de27c315f5018afc)
* [Inspiration on how to integrate mongodb](https://oneuptime.com/blog/post/2026-03-31-mongodb-how-to-build-a-rest-api-with-mongodb-and-aspnet-core/view)
* [Docker healthcheck](https://oneuptime.com/blog/post/2026-03-31-mongodb-docker-health-checks/view)
* [NUnit testcase](https://docs.nunit.org/articles/nunit/writing-tests/attributes/testcase.html)
* [Email regex](https://www.youtube.com/watch?v=8IL_oYyRG_I)
