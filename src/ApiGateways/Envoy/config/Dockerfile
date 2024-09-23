FROM envoyproxy/envoy:v1.31-latest

COPY ["/src/ApiGateways/Envoy/config/envoy.yaml","/etc/envoy/envoy.yaml" ]


COPY ["/src/ApiGateways/Envoy/Certs","/etc/ssl/certs" ]

# Expose ports
# 5101 for service
# 9901 for admin
EXPOSE 9901 5101

# Run Envoy
CMD ["/usr/local/bin/envoy", "-c", "/etc/envoy/envoy.yaml", "--service-cluster", "webapigw"]