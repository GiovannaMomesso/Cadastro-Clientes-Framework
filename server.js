const express = require('express')

const app = express()
app.use(express.json())

let usuarios = [
    {
        nome:"Everton",
        idade:46
    },
    {
        nome:"Raul Galdino",
        idade:69
    }
]

app.get('/', function (req,res) {
  res.send("Rota Inicial da minha api")  
})

app.get('/usuarios', function (req, res) {
    res.json(usuarios)
})

app.post('/usuarios/criar', function (req, res) {
    const novoUsuario = {
        nome:req.body.nome,
        idade: req.body.idade
    }
    usuarios.push(novoUsuario)
    res.status(201).json(novoUsuario)
})

app.listen(3000, () =>{
    console.log("O servidor ta rodando na porta 3000")
})