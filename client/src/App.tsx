import './App.css'
import {StateleSSEClient} from "statele-sse"
import {useEffect, useState} from "react";
import {MyControllerclassClient,  type MyEntity} from "./generated-client.ts";

const sse = new StateleSSEClient('http://localhost:5059/sse')

const client = new MyControllerclassClient("http://localhost:5059")
function App() {

    const [data, setData] = useState<MyEntity[]>([])

    useEffect(() => {
        sse.listen(
            async (id) => {
                const data = await client.myEndpoint(id)
                return data;
            },
            (messages) => {
                setData(messages)
            }
        )
    }, [])

    return (
        <>
            {
                data.map(d => {
                    return <div key={d.id}>

                        {d.myProperty}
                        <button onClick={() => {
                            client.delete(d)
                        }}>delete</button>
                        <button onClick={() => {
                            client.update({...d, myProperty: "new value"})
                        }}>update</button>
                    </div>
                })
            }
            <button onClick={() => {
                client.insert();
            }}>Insert</button>
        </>
    )
}

export default App
