# ===================================================================================================
# Stage 1: Base image for development
FROM node:18 AS development

# Set the working directory
WORKDIR /app

# Install the Angular CLI globally
RUN npm install -g @angular/cli

# Copy package.json and lock files to the working directory
COPY ["src/WebApps/WebSPA/package.json", "src/WebApps/WebSPA/package-lock.json*", "src/WebApps/WebSPA/npm-shrinkwrap.json*", "./"]

# Install dependencies
RUN npm install

# Copy the Angular workspace configuration files
COPY ["src/WebApps/WebSPA/angular.json", "src/WebApps/WebSPA/tsconfig.json", "src/WebApps/WebSPA/tsconfig.app.json", "./"]

# Copy the Angular application code
COPY ["src/WebApps/WebSPA", "./"]

# Build the Angular application for production
RUN npm run build --prod

# Expose port 4200 for Angular development server
#EXPOSE 443
EXPOSE 8080
EXPOSE 4201

# Start Angular application in development mode with file watching enabled
#CMD ["ng", "serve", "--host", "0.0.0.0", "--port", "8080"]
CMD ["ng", "serve", "--host", "0.0.0.0", "--port", "8080", "--configuration", "production"]
