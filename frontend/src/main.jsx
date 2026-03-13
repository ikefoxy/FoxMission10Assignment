import React from 'react';
import { createRoot } from 'react-dom/client';
import App from './App';
import './styles.css';

// This is the single entry point for the React app.
createRoot(document.getElementById('root')).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
