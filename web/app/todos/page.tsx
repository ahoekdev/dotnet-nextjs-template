import { Suspense } from "react";

import { getApiItems } from "@/lib/api/__generated__/items/items";

async function TodoList() {
  const response = await getApiItems();

  return (
    <ul>
      {response.data.map((item) => (
        <li key={item.name}>{item.name}</li>
      ))}
    </ul>
  );
}

export default function TodosPage() {
  return (
    <main>
      <h1>Todos</h1>
      <Suspense fallback={<p>Loading…</p>}>
        <TodoList />
      </Suspense>
    </main>
  );
}
