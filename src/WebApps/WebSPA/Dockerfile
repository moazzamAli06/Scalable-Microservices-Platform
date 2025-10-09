# # ===================================================================================================
# # Stage 1: Base image for development
# FROM node:22.9.0 AS development

# # Set the working directory
# WORKDIR /app

# # Install the Angular CLI globally
# RUN npm install -g @angular/cli

# # Copy package.json and lock files to the working directory
# COPY ["src/WebApps/WebSPA/package.json", "src/WebApps/WebSPA/package-lock.json*", "src/WebApps/WebSPA/npm-shrinkwrap.json*", "./"]

# # Install dependencies
# RUN npm install

# # Copy the Angular workspace configuration files
# COPY ["src/WebApps/WebSPA/angular.json", "src/WebApps/WebSPA/tsconfig.json", "src/WebApps/WebSPA/tsconfig.app.json", "./"]

# # Copy the Angular application code
# COPY ["src/WebApps/WebSPA", "./"]

# # Build the Angular application for production
# RUN npm run build --prod

# # Expose port 4200 for Angular development server
# #EXPOSE 443
# EXPOSE 8080
# EXPOSE 4201

# # Start Angular application in development mode with file watching enabled
# #CMD ["ng", "serve", "--host", "0.0.0.0", "--port", "8080"]
# CMD ["ng", "serve", "--host", "0.0.0.0", "--port", "8080", "--configuration", "production"]

# ===================================================================================================
# Define a variable to specify the environment
ARG ENVIRONMENT=production
# Stage 2: Production build
FROM node:22.9.0 AS builder

# Set the working directory
WORKDIR /app

# Install the Angular CLI globally
RUN npm install -g @angular/cli

# Copy package.json and lock files to the working directory
COPY ["src/WebApps/WebSPA/package.json", "src/WebApps/WebSPA/package-lock.json*", "src/WebApps/WebSPA/npm-shrinkwrap.json*", "./"]

# Install dependencies
RUN npm install --legacy-peer-deps

# Copy the Angular workspace configuration files
COPY ["src/WebApps/WebSPA/angular.json", "src/WebApps/WebSPA/tsconfig.json", "src/WebApps/WebSPA/tsconfig.app.json", "./"]

# Copy the Angular application code
COPY ["src/WebApps/WebSPA", "./"]

# Use the ENVIRONMENT argument to build differently for each environment
ARG ENVIRONMENT
RUN if [ "$ENVIRONMENT" = "localhost" ]; then \
      npm run build:localhost; \
    elif [ "$ENVIRONMENT" = "development" ]; then \
      npm run build:dev; \
    elif [ "$ENVIRONMENT" = "staging" ]; then \
      npm run build:staging; \
    else \
      npm run build:prod; \
    fi
# ===================================================================================================
# ===================================================================================================
# Stage 3: Serve the production build with NGINX
FROM nginx:alpine AS production

COPY ["src/WebApps/WebSPA/nginx.conf", "/etc/nginx/nginx.conf"]

# Copy the built Angular app from the previous stage to NGINX
COPY --from=builder /app/dist/WebSPA /usr/share/nginx/html

# Expose port 8080 for NGINX
EXPOSE 8080

# Start NGINX server
CMD ["nginx", "-g", "daemon off;"]

