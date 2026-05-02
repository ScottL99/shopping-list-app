"use client";

import { useEffect, useState } from "react";

type Item = {
  id: number;
  name: string;
  quantity: number;
  isPurchased: boolean;
};

const API_URL = "http://localhost:5013/lists";

export default function Home() {
  const [items, setItems] = useState<Item[]>([]);
  const [name, setName] = useState("");
  const [quantity, setQuantity] = useState(1);

  // 查看 READ
  const getItems = async () => {
    const res = await fetch(API_URL);
    const data = await res.json();
    setItems(data);
  };

  useEffect(() => {
    getItems();
  }, []);

  // 新增 CREATE
  const addItem = async () => {
    if (!name.trim()) return;

    await fetch(API_URL, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        name,
        quantity,
        isPurchased: false,
      }),
    });

    setName("");
    setQuantity(1);
    getItems();
  };

  // 更新 UPDATE
  const togglePurchased = async (item: Item) => {
    await fetch(`${API_URL}/${item.id}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        ...item,
        isPurchased: !item.isPurchased,
      }),
    });

    getItems();
  };

  // 刪除 DELETE
  const deleteItem = async (id: number) => {
    await fetch(`${API_URL}/${id}`, {
      method: "DELETE",
    });

    getItems();
  };

  return (
    <main className="min-h-screen flex flex-col items-center p-10 bg-zinc-50 text-black">
      <h1 className="text-3xl font-bold mb-6">Shopping List</h1>

      <div className="flex gap-2 mb-6">
        <input
          className="border p-2 rounded"
          value={name}
          onChange={(e) => setName(e.target.value)}
          placeholder="Item name"
        />

        <input
          className="border p-2 rounded w-24"
          type="number"
          value={quantity}
          onChange={(e) => setQuantity(Number(e.target.value))}
        />

        <button
          onClick={addItem}
          className="bg-black text-white px-4 py-2 rounded"
        >
          Add
        </button>
      </div>

      <div className="w-full max-w-md flex flex-col gap-3">
        {items.map((item) => (
          <div
            key={item.id}
            className="bg-white border rounded p-4 flex justify-between items-center"
          >
            <div>
              <p className="font-bold">{item.name}</p>
              <p>Qty: {item.quantity}</p>
              <p>{item.isPurchased ? "Purchased" : "Not purchased"}</p>
            </div>

            <div className="flex gap-2">
              <button
                onClick={() => togglePurchased(item)}
                className="border px-3 py-1 rounded"
              >
                Purchased?
              </button>

              <button
                onClick={() => deleteItem(item.id)}
                className="bg-red-500 text-white px-3 py-1 rounded"
              >
                Delete
              </button>
            </div>
          </div>
        ))}
      </div>
    </main>
  );
}