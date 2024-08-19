const Serilog = require('serilog');

const logger = Serilog.configure()
    .writeTo.Console()
    .createLogger();

module.exports = logger;
