# # ;-------------;
# # ; Build stage ;
# # ;-------------;
# FROM node:20-alpine as builder

# WORKDIR /app

# # Copy package.json and package-lock.json
# COPY package*.json ./

# RUN npm i -g pnpm

# COPY . .

# RUN --mount=type=cache,id=pnpm-store,target=/root/.pnpm-store \
#     pnpm install --frozen-lockfile && \
#     pnpm build

# # ;---------------;
# # ; Runtime stage ;
# # ;---------------;
# FROM nginx:stable-alpine as runtime

# COPY --from=builder /app/dist/angular-boilerplate /usr/share/nginx/html

# EXPOSE 80

# CMD ["nginx", "-g", "daemon off;"]

# ============================================================================================

## Stage 1: Build the Angular application
#FROM node:18 AS build
#
## Set the working directory
#WORKDIR /app
#
## Copy package.json and lock files to the working directory
#COPY ["src/Web Apps/WebSPA/package.json", "src/Web Apps/WebSPA/package-lock.json*", "src/Web Apps/WebSPA/npm-shrinkwrap.json*", "./"]
#
## Copy angular.json file to the working directory
#COPY ["src/Web Apps/WebSPA/angular.json", "./"]
#
#COPY ["src/Web Apps/WebSPA/tsconfig.json","src/Web Apps/WebSPA/tsconfig.app.json", "./"]
#
#COPY ["src/Web Apps/WebSPA", "./"]
## Install dependencies
#RUN npm install
#
## Copy the Angular application code
#COPY . .
#
## Build the Angular application
#RUN npm run build -- --configuration production
#
## Stage 2: Serve the Angular application
#FROM nginx:alpine
#
## Copy SSL certificates (if you have pre-generated certificates)
#COPY ["src/Web Apps/WebSPA/Certificate/key.pem", "/etc/nginx/ssl/key.pem"]
#COPY ["src/Web Apps/WebSPA/Certificate/certificate.pem", "/etc/nginx/ssl/certificate.pem"]
#
## Nginx configuration for HTTPS
#COPY ["src/Web Apps/WebSPA/nginx.conf", "/etc/nginx/nginx.conf"]
#
## Copy the built Angular application from the previous stage
#COPY --from=build /app/dist/WebSPA /usr/share/nginx/html
#
## Expose port 80 to access the application
#EXPOSE 80
#EXPOSE 443
## Start Nginx server
#CMD ["nginx", "-g", "daemon off;"]
# ============================================================================================
#
## Use the official Node.js image.
#FROM node:18
#
## Set the working directory.
#WORKDIR /app
#
## Install Angular CLI globally.
#RUN npm install -g @angular/cli
#
## Copy package.json and lock files to the working directory
#COPY ["src/Web Apps/WebSPA/package.json", "src/Web Apps/WebSPA/package-lock.json*", "src/Web Apps/WebSPA/npm-shrinkwrap.json*", "./"]
#
#RUN npm install
#
#COPY ["src/Web Apps/WebSPA", "./"]
#
## Copy the application code.
#COPY . .
#
## Expose the port Angular is running on.
#EXPOSE 4200
#
## Start the Angular application with development server.
#CMD ["ng", "serve", "--host", "0.0.0.0"]

# ===================================================================================================
# Stage 1: Base image for development
FROM node:18 AS development

# Set the working directory
WORKDIR /app

# Install the Angular CLI globally
RUN npm install -g @angular/cli

# Copy package.json and lock files to the working directory
COPY ["src/Web Apps/WebSPA/package.json", "src/Web Apps/WebSPA/package-lock.json*", "src/Web Apps/WebSPA/npm-shrinkwrap.json*", "./"]

# Install dependencies
RUN npm install --no-cache

# Copy the Angular workspace configuration files
COPY ["src/Web Apps/WebSPA/angular.json", "src/Web Apps/WebSPA/tsconfig.json", "src/Web Apps/WebSPA/tsconfig.app.json", "./"]

# Copy the Angular application code
COPY ["src/Web Apps/WebSPA", "./"]

# Expose port 4200 for Angular development server
EXPOSE 443
EXPOSE 80

# Start Angular application in development mode with file watching enabled
CMD ["ng", "serve", "--host", "0.0.0.0", "--port", "443", "--poll", "2000"]
#
## Stage 2: Build the Angular application for production
#FROM node:18 AS build
#
## Set the working directory
#WORKDIR /app
#
## Copy the Angular workspace configuration files
#COPY ["src/Web Apps/WebSPA/package.json", "src/Web Apps/WebSPA/package-lock.json*", "./"]
#COPY ["src/Web Apps/WebSPA/angular.json", "src/Web Apps/WebSPA/tsconfig.json", "src/Web Apps/WebSPA/tsconfig.app.json", "./"]
#
## Install dependencies
#RUN npm install
#
## Copy the Angular application code
#COPY ["src/Web Apps/WebSPA", "./"]
#
## Verify if angular.json and other configuration files exist
#RUN ls -la
#
## Build the Angular application
#RUN npm run build -- --configuration production
#
## Stage 3: Serve the Angular application
#FROM nginx:alpine
#
## Copy SSL certificates (if you have pre-generated certificates)
#COPY ["src/Web Apps/WebSPA/Certificate/key.pem", "/etc/nginx/ssl/key.pem"]
#COPY ["src/Web Apps/WebSPA/Certificate/certificate.pem", "/etc/nginx/ssl/certificate.pem"]
#
## Nginx configuration for HTTPS
#COPY ["src/Web Apps/WebSPA/nginx.conf", "/etc/nginx/nginx.conf"]
#
## Copy the built Angular application from the previous stage
#COPY --from=build /app/dist/WebSPA /usr/share/nginx/html
#
## Expose ports for HTTP and HTTPS
#EXPOSE 80
#EXPOSE 443
#
## Start Nginx server
#CMD ["nginx", "-g", "daemon off;"]

