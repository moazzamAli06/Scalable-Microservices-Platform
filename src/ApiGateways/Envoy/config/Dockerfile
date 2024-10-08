FROM envoyproxy/envoy:v1.24.0

COPY ["/src/ApiGateways/Envoy/config/envoy.yaml","/etc/envoy/envoy.yaml" ]


COPY ["/src/ApiGateways/Envoy/Certs","/etc/ssl/certs" ]

RUN chmod go+r /etc/envoy/envoy.yaml

# Expose ports
# 5101 for service
# 9901 for admin
EXPOSE 9901 5101 5001

# Run Envoy
CMD ["/usr/local/bin/envoy", "-c", "/etc/envoy/envoy.yaml"]