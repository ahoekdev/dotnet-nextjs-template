"use client";

import { useActionState } from "react";

import { addItem } from "./actions";

export function AddItemForm() {
  const [state, formAction, pending] = useActionState(addItem, { name: "" });

  return (
    <form action={formAction}>
      <label htmlFor="name">Name</label>
      <input
        id="name"
        name="name"
        required
        maxLength={200}
        defaultValue={state.name}
      />
      <p aria-live="polite">{state.error}</p>
      <button type="submit" disabled={pending}>
        Add item
      </button>
    </form>
  );
}
