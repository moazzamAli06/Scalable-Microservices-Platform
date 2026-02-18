require('dotenv').config({
  path: `.env.${process.env.ENVIRONMENT || 'localhost'}`
});
const fs = require('fs');
const axios = require('axios');
const https = require('https');

const TRANSLATIONS_URL =
  process.env.TRANSLATIONS_URL ||
  'https://promentum-storage.fra1.cdn.digitaloceanspaces.com/promentum-storage/translations/translation.json';

/**
 * Build a nested object from a dot-separated path (e.g. "auth.login.title" -> { auth: { login: { title: value } } })
 */
function setNested(obj, path, value) {
  const keys = path.split('.');
  let current = obj;
  for (let i = 0; i < keys.length - 1; i++) {
    const k = keys[i];
    if (!(k in current)) current[k] = {};
    current = current[k];
  }
  current[keys[keys.length - 1]] = value;
}

/**
 * Convert flat array [{ Key, LanguageCode, Value }, ...] into { en: { ... }, da: { ... } } nested objects
 */
function arrayToNestedByLocale(items) {
  const byLocale = {};
  for (const item of items) {
    const locale = item.LanguageCode || item.languageCode;
    const key = item.Key || item.key;
    const value = item.Value !== undefined ? item.Value : item.value;
    if (!locale || !key) continue;
    if (!byLocale[locale]) byLocale[locale] = {};
    setNested(byLocale[locale], key, value);
  }
  return byLocale;
}

async function fetchAndFlattenTranslations() {
  console.log('Fetching translations...');
  console.log(`URL: ${TRANSLATIONS_URL}`);
  try {
    const response = await axios.get(TRANSLATIONS_URL, {
      httpsAgent: new https.Agent({
        rejectUnauthorized: false
      })
    });
    const data = response.data;

    // Support both array format (DO storage) and object format (legacy API)
    let translations;
    if (Array.isArray(data)) {
      translations = arrayToNestedByLocale(data);
    } else if (typeof data === 'object' && data !== null) {
      translations = data;
    } else {
      throw new Error('Unexpected translation response format');
    }

    const outputDir = './src/assets/i18n/';
    if (!fs.existsSync(outputDir)) {
      fs.mkdirSync(outputDir, { recursive: true });
    }

    for (const locale in translations) {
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
