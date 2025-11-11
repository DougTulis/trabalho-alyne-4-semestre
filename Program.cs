using System;
using System.Collections.Generic;
using System.Globalization;

namespace TrabalhoAlyne
{
    // Modelo de Produto
    class Product
    {
        public string Name { get; }
        public decimal Price { get; }
        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
        public override string ToString() => $"{Name} - {Price.ToString("C", CultureInfo.CurrentCulture)}";
    }

    // Carrinho simples
    class Cart
    {
        private readonly List<Product> _items = new();

        public IReadOnlyList<Product> Items => _items.AsReadOnly();

        public void Add(Product p) => _items.Add(p);

        public decimal Total()
        {
            decimal sum = 0m;
            foreach (var i in _items) sum += i.Price;
            return sum;
        }

        public void Clear() => _items.Clear();
    }

    // Strategy: interface para pagamento
    interface IPaymentStrategy
    {
        // Processa o pagamento e retorna true se sucesso
        bool Pay(decimal amount);
        string MethodName { get; }
    }

    // Estratégia 1: Cartão de Crédito (simulada)
    class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;
        private readonly string _cardHolder;
        private readonly string _expiry;
        public string MethodName => "Cartão de Crédito";

        public CreditCardPayment(string cardNumber, string cardHolder, string expiry)
        {
            _cardNumber = cardNumber;
            _cardHolder = cardHolder;
            _expiry = expiry;
        }

        public bool Pay(decimal amount)
        {
            // Simulação: validações simples
            if (string.IsNullOrWhiteSpace(_cardNumber) || _cardNumber.Length < 12)
            {
                Console.WriteLine("Número de cartão inválido.");
                return false;
            }

            Console.WriteLine($"Processando pagamento com {_cardHolder} (****{_cardNumber[^4..]})...");
            // Simula sucesso
            Console.WriteLine($"Pagamento de {amount.ToString("C")} efetuado com sucesso via Cartão.");
            return true;
        }
    }

    // Estratégia 2: PayPal (simulada)
    class PayPalPayment : IPaymentStrategy
    {
        private readonly string _email;
        public string MethodName => "PayPal";

        public PayPalPayment(string email)
        {
            _email = email;
        }

        public bool Pay(decimal amount)
        {
            if (string.IsNullOrWhiteSpace(_email) || !_email.Contains("@"))
            {
                Console.WriteLine("E-mail PayPal inválido.");
                return false;
            }

            Console.WriteLine($"Conectando na conta PayPal ({_email})...");
            // Simula sucesso
            Console.WriteLine($"Pagamento de {amount.ToString("C")} efetuado com sucesso via PayPal.");
            return true;
        }
    }

    // Estratégia 3: Pix (simulado, comum no Brasil)
    class PixPayment : IPaymentStrategy
    {
        private readonly string _pixKey;
        public string MethodName => "Pix";

        public PixPayment(string pixKey)
        {
            _pixKey = pixKey;
        }

        public bool Pay(decimal amount)
        {
            if (string.IsNullOrWhiteSpace(_pixKey))
            {
                Console.WriteLine("Chave Pix inválida.");
                return false;
            }

            Console.WriteLine($"Gerando QR Code / instrução Pix para chave {_pixKey}...");
            // Simula espera e confirmação
            Console.WriteLine($"Pagamento de {amount.ToString("C")} efetuado com sucesso via Pix.");
            return true;
        }
    }

    // Checkout: usa uma estratégia de pagamento
    class Checkout
    {
        private readonly Cart _cart;
        private IPaymentStrategy _paymentStrategy;

        public Checkout(Cart cart)
        {
            _cart = cart;
        }

        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            _paymentStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public bool ProcessPayment()
        {
            if (_cart.Items.Count == 0)
            {
                Console.WriteLine("Carrinho vazio. Nada a pagar.");
                return false;
            }

            if (_paymentStrategy == null)
            {
                Console.WriteLine("Nenhuma forma de pagamento selecionada.");
                return false;
            }

            decimal amount = _cart.Total();
            Console.WriteLine($"Total a pagar: {amount.ToString("C")}");
            Console.WriteLine($"Usando método: {_paymentStrategy.MethodName}");

            bool success = _paymentStrategy.Pay(amount);
            if (success)
            {
                Console.WriteLine("Pagamento confirmado. Pedido finalizado.");
                _cart.Clear();
                return true;
            }
            else
            {
                Console.WriteLine("Falha no pagamento. Tente outro método.");
                return false;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Loja de Console (exemplo Strategy Pattern) ===\n");

            // Produtos de exemplo
            var p1 = new Product("Camiseta", 59.90m);
            var p2 = new Product("Caneca", 24.50m);
            var p3 = new Product("Livro: Design Patterns", 129.00m);

            var cart = new Cart();
            cart.Add(p1);
            cart.Add(p3);

            Console.WriteLine("Itens no carrinho:");
            foreach (var it in cart.Items)
                Console.WriteLine($" - {it}");
            Console.WriteLine();

            var checkout = new Checkout(cart);

            // Mostra opções de pagamento
            Console.WriteLine("Escolha uma forma de pagamento:");
            Console.WriteLine("1 - Cartão de Crédito");
            Console.WriteLine("2 - PayPal");
            Console.WriteLine("3 - Pix");
            Console.Write("Opção (1-3): ");

            string? option = Console.ReadLine();
            Console.WriteLine();

            // Se o usuário não digitar nada corretamente, escolhemos Pix como default
            switch (option)
            {
                case "1":
                    // Para demo: usamos dados fictícios
                    var cc = new CreditCardPayment(cardNumber: "4111111111111111", cardHolder: "João Silva", expiry: "12/25");
                    checkout.SetPaymentStrategy(cc);
                    break;
                case "2":
                    var pp = new PayPalPayment(email: "joao.silva@example.com");
                    checkout.SetPaymentStrategy(pp);
                    break;
                case "3":
                    var pix = new PixPayment(pixKey: "joao.silva@bank");
                    checkout.SetPaymentStrategy(pix);
                    break;
                default:
                    Console.WriteLine("Opção inválida ou vazia. Usando Pix por padrão.");
                    var defaultPix = new PixPayment(pixKey: "lojavirtual@pix");
                    checkout.SetPaymentStrategy(defaultPix);
                    break;
            }

            Console.WriteLine();
            // Processa pagamento
            checkout.ProcessPayment();

            Console.WriteLine("\nPressione qualquer tecla para encerrar...");
            Console.ReadKey();
        }
    }
}
