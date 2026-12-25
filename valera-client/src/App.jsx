import { useState } from "react";
import ValeraList from "./components/ValeraList";
import ValeraStats from "./components/ValeraStats";
import "./styles/style.css";

function App() {
  const [selectedId, setSelectedId] = useState(null);

  return selectedId === null ? (
    <ValeraList onSelect={setSelectedId} />
  ) : (
    <ValeraStats
      id={selectedId}
      onBack={() => setSelectedId(null)}
    />
  );
}

export default App;