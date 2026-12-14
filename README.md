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
To access Admin UI, run the separate QuickLine.AdminFrontend project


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
