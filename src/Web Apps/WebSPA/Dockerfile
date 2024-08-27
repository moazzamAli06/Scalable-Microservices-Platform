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


# Stage 1: Build the Angular application
FROM node:18 AS build

# Set the working directory
WORKDIR /app

# Copy package.json and lock files to the working directory
COPY ["src/Web Apps/WebSPA/package.json", "src/Web Apps/WebSPA/package-lock.json*", "src/Web Apps/WebSPA/npm-shrinkwrap.json*", "./"]

# Copy angular.json file to the working directory
COPY ["src/Web Apps/WebSPA/angular.json", "./"]

COPY ["src/Web Apps/WebSPA/tsconfig.json","src/Web Apps/WebSPA/tsconfig.app.json", "./"]

COPY ["src/Web Apps/WebSPA", "./"]
# Install dependencies
RUN npm install

# Copy the Angular application code
COPY . .

# Build the Angular application
RUN npm run build -- --configuration production

# Stage 2: Serve the Angular application
FROM nginx:alpine

# Copy SSL certificates (if you have pre-generated certificates)
COPY ["src/Web Apps/WebSPA/Certificate/key.pem", "/etc/nginx/ssl/key.pem"]
COPY ["src/Web Apps/WebSPA/Certificate/certificate.pem", "/etc/nginx/ssl/certificate.pem"]

# Nginx configuration for HTTPS
COPY ["src/Web Apps/WebSPA/nginx.conf", "/etc/nginx/nginx.conf"]

# Copy the built Angular application from the previous stage
COPY --from=build /app/dist/WebSPA /usr/share/nginx/html

# Expose port 80 to access the application
EXPOSE 80
EXPOSE 443
# Start Nginx server
CMD ["nginx", "-g", "daemon off;"]
