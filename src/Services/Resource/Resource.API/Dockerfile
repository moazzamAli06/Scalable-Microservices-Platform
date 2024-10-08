#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

# FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8-windowsservercore-ltsc2019
#FROM node:lts-alpine
#ARG source
#
#EXPOSE 80
#EXPOSE 443
#
#WORKDIR /inetpub/wwwroot
#COPY ${source:-obj/Docker/publish} .

# Use the Node.js LTS Alpine image as the base
FROM node:lts-alpine

# Expose ports 80 and 443 for the application

EXPOSE 6105
EXPOSE 6005

EXPOSE 80
EXPOSE 443

# Set the working directory
WORKDIR /app

# Copy package.json and lock files to the working directory
COPY ["src/Services/Resource/Resource.API/package.json", "src/Services/Resource/Resource.API/package-lock.json*", "src/Services/Resource/Resource.API/npm-shrinkwrap.json*", "./"]

# Install dependencies (including dev dependencies for TypeScript)
RUN npm install --silent

# Copy the rest of your application source code to the working directory
COPY src/Services/Resource/Resource.API/ .

# Compile TypeScript to JavaScript
RUN npm run build

# Change ownership of the app directory to the node user
RUN chown -R node /app

# Switch to a non-root user
USER node

# Start the application using the compiled JavaScript files
CMD ["node", "dist/server.js"]

