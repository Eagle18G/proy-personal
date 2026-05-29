import os
import requests
from dotenv import load_dotenv

load_dotenv()

NOTION_TOKEN = os.getenv("NOTION_TOKEN")
NOTION_DATABASE_ID = os.getenv("NOTION_DATABASE_ID")
NOTION_VERSION = "2022-06-28"

class NotionSync:
    def __init__(self):
        self.headers = {
            "Authorization": f"Bearer {NOTION_TOKEN}",
            "Content-Type": "application/json",
            "Notion-Version": NOTION_VERSION
        }

    def update_project_status(self, project_name, content):
        url = f"https://api.notion.com/v1/pages/{NOTION_DATABASE_ID}"
        data = {
            "properties": {
                "Nombre del Proyecto": {"title": [{"text": {"content": project_name}}]},
                "Estado": {"select": {"name": "En progreso"}}
            },
            "children": [
                {
                    "object": "block",
                    "type": "paragraph",
                    "paragraph": {
                        "rich_text": [{"type": "text", "text": {"content": content[:2000]}}]
                    }
                }
            ]
        }
        try:
            response = requests.patch(url, headers=self.headers, json=data)
            if response.status_code == 200:
                return {"status": "success", "message": "Proyecto actualizado en Notion"}
            return {"status": "error", "message": response.text}
        except Exception as e:
            return {"status": "error", "message": str(e)}
