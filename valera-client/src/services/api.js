const API_URL = "http://localhost:5000/api/Valera";

export async function getValeras() {
  const response = await fetch(API_URL);

  if (!response.ok) {
    throw new Error("Не удалось загрузить список Валер");
  }

  return response.json();
}

export async function getValera(id) {
  const response = await fetch(`${API_URL}/${id}`);

  if (!response.ok) {
    throw new Error("Валера не найдена");
  }

  return response.json();
}

export async function createValera(valera) {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(valera),
  });

  if (!response.ok) {
    throw new Error("Не удалось создать Валеру");
  }

  return response.json();
}

export async function performAction(id, actionName) {
  const response = await fetch(
    `${API_URL}/${id}/action/${actionName}`,
    {
      method: "POST",
    }
  );

  if (!response.ok) {
    throw new Error("Не удалось выполнить действие");
  }

  return response.json();
}