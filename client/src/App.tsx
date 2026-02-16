import './App.css'
import {StateleSSEClient} from "statele-sse";
import {use, useEffect, useState} from "react";
import {MyControllerclassClient, type MyEntity} from "./generated-client.ts";

const sse = new StateleSSEClient('http://localhost:5059/sse')

const client = new MyControllerclassClient("http://localhost:5059");

function App() {

    const [data, setData] = useState<MyEntity[]>([])

    useEffect(() => {
        sse.listen(
           async (id) => {
                const result = await client.myEndpoint(id)
               return result;
            },
            (data) => {
                setData(data)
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
                            client.update({...d, myProperty: "changed value"})
                        }
                        }>Update this thing</button>
                        <button onClick={() => {
                            client.delete(d)
                        }}>Delete this thing</button>
                    </div>
                })
            }

            <button onClick={() => {
                client.insert();
            }}>Add new thing</button>

        </>
    )
}

export default App
