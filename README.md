HEAD
# ContainerPOC

This project shows a setup for sending and receiving messages with .Net console applications via a RabbitMQ instance.
The purpose of this project is to gain knowledge regarding 
- Containerization
- Messaging via RabbitMQ
- Gitflow Actions

## Prerequisites
You will need a local installation of [Docker Desktop](https://www.docker.com/products/docker-desktop)

## How to start
In the root of the project there is a buid.cmd file. This batch file, if executed from the root, will start the creation of several Docker Images.
- rabbitmq_nravl:latest
- consumer_app:latest
- publisher_app:latest

You can find these container images in your Docker Desktop.

## How to run
In the root of the project there is a docker-compose.yml file. This file defines and combines the three container images to run together and be linked to eachother in a virtual network.
Just run this command in the root folder of this repo
``` bash
docker-compose up -d
```
In Docker Desktop you will see the containers have been started

## Checking the workings
### Via RabbitMQ management interface
The RabbitMQ instance is equiped with the management-plugin. A port has been mapped from your local machine into the container.
Unless you have changed this in the docker-compose.yml file this will be accessible via
``` bash
http://localhost:15672/
```
Here you can login with the default username/password (guest/guest) that is configured for RabbitMQ (again, unless you've changed that of course).
### Via Docker Desktop
In Docker Desktop, you can view the details of running containers.
By requesting to see the ' View Details'  you are able to see the logging of the Consumer_app or the Publisher_App.