#!/usr/bin/env node
import fs from 'fs';
import path from 'path';

const PORT_TEAMS = [
  { name: 'Porto', colors: ['#003DA5', '#FFFFFF'], abbr: 'FCP' },
  { name: 'Benfica', colors: ['#E31821', '#FFFFFF'], abbr: 'SLB' },
  { name: 'Sporting', colors: ['#1DB054', '#FFFFFF'], abbr: 'SCP' },
  { name: 'Braga', colors: ['#CE1126', '#FFFFFF'], abbr: 'SCB' },
  { name: 'Guimarães', colors: ['#006B3F', '#FFFFFF'], abbr: 'VSC' }
];

const PLAYER_NAMES = [
  'Cristiano Ronaldo', 'Bruno Fernandes', 'João Félix', 'Ruben Dias', 'Luis Neto',
  'Diogo Costa', 'Pepe', 'Nélson Semedo', 'Mário Rui', 'Paulo Oliveira',
  'Danilo Pereira', 'Vitinha', 'João Palhinha', 'Renato Sanches', 'Matheus Nunes',
  'Gonçalo Guedes', 'Rafael Leão', 'Diogo Jota', 'Conceição', 'Pauleta',
  'Eusébio', 'Nani', 'Rui Costa', 'Figo', 'João Gilberto',
  'Ricardo Carvalho', 'Simão Sabrosa', 'Quaresma', 'Cannavaro', 'Deco',
  'Barbosa', 'Pacheco', 'Rolão', 'Tomás Paçó', 'Coelho',
  'Silva', 'Santos', 'Oliveira', 'Costa', 'Martins',
  'Ferreira', 'Gomes', 'Lopes', 'Neves', 'Telles'
];

function getTeam(number) {
  return PORT_TEAMS[Math.floor((number - 1) % PORT_TEAMS.length)];
}

function getRarity(number) {
  if (number <= 120) return 'Common';
  if (number <= 170) return 'Uncommon';
  if (number <= 190) return 'Rare';
  return 'Ultra Rare';
}

function getPlayerName(number) {
  return PLAYER_NAMES[(number - 1) % PLAYER_NAMES.length];
}

function generateCard(number, team, rarity, playerName) {
  const primaryColor = team.colors[0];
  const secondaryColor = team.colors[1];
  
  const rarityGradient = rarity === 'Ultra Rare' 
    ? '#FFD700' 
    : rarity === 'Rare' 
    ? '#C0C0C0' 
    : rarity === 'Uncommon' 
    ? '#CD7F32' 
    : '#E8E8E8';

  const svg = `<?xml version="1.0" encoding="UTF-8"?>
<svg width="200" height="280" xmlns="http://www.w3.org/2000/svg">
  <defs>
    <linearGradient id="cardGradient" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" style="stop-color:${primaryColor};stop-opacity:1" />
      <stop offset="100%" style="stop-color:${primaryColor}dd;stop-opacity:1" />
    </linearGradient>
    <linearGradient id="rarityGradient" x1="0%" y1="0%" x2="100%" y2="0%">
      <stop offset="0%" style="stop-color:${rarityGradient};stop-opacity:0.3" />
      <stop offset="50%" style="stop-color:${rarityGradient};stop-opacity:0.6" />
      <stop offset="100%" style="stop-color:${rarityGradient};stop-opacity:0.3" />
    </linearGradient>
  </defs>
  
  <!-- Background -->
  <rect width="200" height="280" fill="url(#cardGradient)"/>
  
  <!-- Rarity shimmer -->
  <rect width="200" height="280" fill="url(#rarityGradient)"/>
  
  <!-- Border -->
  <rect width="200" height="280" fill="none" stroke="${secondaryColor}" stroke-width="3" opacity="0.8"/>
  
  <!-- Top banner with team -->
  <rect width="200" height="50" fill="${secondaryColor}" opacity="0.9"/>
  <text x="100" y="35" font-family="Arial, sans-serif" font-size="24" font-weight="bold" 
        text-anchor="middle" fill="${primaryColor}">
    ${team.abbr}
  </text>
  
  <!-- Number badge (top-left) -->
  <circle cx="30" cy="90" r="22" fill="${secondaryColor}" opacity="0.95"/>
  <text x="30" y="100" font-family="Arial, sans-serif" font-size="28" font-weight="bold" 
        text-anchor="middle" fill="${primaryColor}">
    ${number}
  </text>
  
  <!-- Player name area -->
  <rect x="10" y="140" width="180" height="70" fill="${secondaryColor}" opacity="0.15" rx="4"/>
  <text x="100" y="165" font-family="Arial, sans-serif" font-size="14" font-weight="bold" 
        text-anchor="middle" fill="${secondaryColor}">
    ${playerName.substring(0, 18)}
  </text>
  <text x="100" y="185" font-family="Arial, sans-serif" font-size="13" 
        text-anchor="middle" fill="${secondaryColor}">
    Portugal
  </text>
  
  <!-- Rarity badge (bottom) -->
  <rect x="10" y="230" width="180" height="30" fill="${secondaryColor}" opacity="0.2" rx="3"/>
  <text x="100" y="252" font-family="Arial, sans-serif" font-size="12" font-weight="bold" 
        text-anchor="middle" fill="${rarityGradient}">
    ${rarity}
  </text>
</svg>`;

  return svg;
}

// Create output directory
const outputDir = path.join(process.cwd(), 'src', 'StickerVault.Web', 'wwwroot', 'images', 'stickers');
if (!fs.existsSync(outputDir)) {
  fs.mkdirSync(outputDir, { recursive: true });
}

// Generate 200 card images
console.log('🎨 Generating 200 Portuguese football team sticker cards...');
for (let i = 1; i <= 200; i++) {
  const team = getTeam(i);
  const rarity = getRarity(i);
  const playerName = getPlayerName(i);
  const svg = generateCard(i, team, rarity, playerName);
  
  const filename = path.join(outputDir, `sticker-${i}.svg`);
  fs.writeFileSync(filename, svg);
  
  if (i % 20 === 0) {
    process.stdout.write(`\r✓ Generated ${i}/200 cards`);
  }
}

console.log('\n✅ All 200 cards generated successfully!');
console.log(`📁 Cards saved to: ${outputDir}`);
