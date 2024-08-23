#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

# FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2019
FROM node:lts-alpine
#ARG source
#
#EXPOSE 80
#EXPOSE 443
#
#WORKDIR /inetpub/wwwroot
#COPY ${source:-obj/Docker/publish} .


EXPOSE 80
EXPOSE 443

WORKDIR /app
COPY ["src/Services/Resource/Resource.API/package.json", "src/Services/Resource/Resource.API/package-lock.json*", "src/Services/Resource/Resource.API/npm-shrinkwrap.json*", "./"]

RUN npm install --production --silent && mv node_modules ../
COPY src/Services/Resource/Resource.API/ .


RUN chown -R node /app
USER node
CMD ["npm", "start"]
