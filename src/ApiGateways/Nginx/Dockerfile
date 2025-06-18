# Base image for NGINX
FROM nginx:latest

# Copy the custom NGINX configuration file
COPY /src/ApiGateways/Nginx/nginx.conf /etc/nginx/nginx.conf

COPY /src/ApiGateways/Nginx/.well-known /usr/share/nginx/html/.well-known
# Copy SSL certificates
# COPY /src/ApiGateways/Nginx/Certs/tls.crt /etc/ssl/certs/tls.crt
# COPY /src/ApiGateways/Nginx/Certs/tls.key /etc/ssl/certs/tls.key

# Expose ports 8080 (HTTP) and 8443 (HTTPS)
EXPOSE 8080 8443 5001 5101

# Add a healthcheck to ensure that the container is running as expected
HEALTHCHECK --interval=30s --timeout=5s --retries=3 \
  CMD curl --fail http://localhost:8080/ || exit 1

# Command to start NGINX
CMD ["nginx", "-c", "/etc/nginx/nginx.conf", "-g", "daemon off;"]
