# QuickLine

A simplistic queue-management system for use at campus canteen

## Description

This simplistic queue-management system is intended for internal academy usage by external catering service. 
The solution is dockerized and ships with an admin interface as well as a user interface - each connected to a NoSQL database (MongoDB) via a shared API. This program is intended as a POC and will therefore not come with any
installation package. Requires Docker to run.

## Getting Started

To setup project - Enter project terminal
```
docker compose up --build
```
* To access Admin UI, run the separate QuickLine.AdminFrontend project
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
