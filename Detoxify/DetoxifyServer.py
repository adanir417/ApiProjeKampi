from fastapi import FastAPI
from detoxify import Detoxify

app = FastAPI()

@app.get("/detoxify")
async def detoxify(text: str):   
    result = Detoxify('multilingual').predict([text])
    print(result['toxicity'])
    return {
        "Text": text,
        "ToxicityScore": result['toxicity']
    }
   