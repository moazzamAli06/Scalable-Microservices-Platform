require('dotenv').config({
  path: `.env.${process.env.ENVIRONMENT || 'localhost'}`
});
const fs = require('fs');
const axios = require('axios');
const https = require('https');

function flattenObject(obj, prefix = '') {
  const result = {};
  for (const key in obj) {
    if (typeof obj[key] === 'object' && !Array.isArray(obj[key])) {
      Object.assign(result, flattenObject(obj[key], `${prefix}${key}.`));
    } else {
      result[`${prefix}${key}`] = obj[key];
    }
  }
  return result;
}

async function fetchAndFlattenTranslations() {
  console.log('Fetching translations...');
  console.log(`API Base URL: ${process.env.API_BASE_URL}/tr/translation/download`);
  try {
    const response = await axios.get(`${process.env.API_BASE_URL}/tr/translations/download`
      , {
      // headers: {
      //   Authorization: 'Bearer your-token-here' // Replace with your token if required, or remove if not needed
      // }
      httpsAgent: new https.Agent({
           rejectUnauthorized: false // Disable SSL verification for non-production
         })
    }
  );
    const translations = response.data;

    // Ensure the output directory exists
    const outputDir = './src/assets/i18n/';
    if (!fs.existsSync(outputDir)) {
      fs.mkdirSync(outputDir, { recursive: true });
    }

    // Process each locale (en, da)
    for (const locale in translations) {
      //const flattenedTranslations = flattenObject(translations[locale]);
      const outputFile = `${outputDir}${locale}.json`;
      console.log(`Processing locale: ${locale}`);
      fs.writeFileSync(outputFile, JSON.stringify(translations[locale], null, 2), 'utf8');
      console.log(`Generated ${outputFile}`);
    }
  } catch (error) {
    console.error('Error fetching translations:', error.message);
    process.exit(1);
  }
}

fetchAndFlattenTranslations();