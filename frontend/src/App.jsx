import { useEffect, useState } from 'react';
import Heading from './components/Heading';
import BowlerTable from './components/BowlerTable';

function App() {
  const [bowlers, setBowlers] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    async function loadBowlers() {
      try {
        // Ask the ASP.NET API for the filtered bowler list.
        const response = await fetch('/api/bowlers');

        if (!response.ok) {
          throw new Error('Could not load bowlers from the server.');
        }

        const data = await response.json();
        setBowlers(data);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Unknown error occurred.');
      } finally {
        setIsLoading(false);
      }
    }

    loadBowlers();
  }, []);

  return (
    <main className="container">
      <Heading />

      {isLoading && <p className="status-message">Loading bowlers...</p>}
      {error && <p className="status-message error">{error}</p>}
      {!isLoading && !error && <BowlerTable bowlers={bowlers} />}
    </main>
  );
}

export default App;
