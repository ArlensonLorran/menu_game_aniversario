using Godot;
using System;

public partial class Menu_Principal : Control
{
    // O atributo [Export] expõe a variável para o Inspector do Godot
    [Export(PropertyHint.File, "*.tscn")]
    public string CenaDoJogo { get; set; } = "res://fases/jogo.tscn"; 
	// Called when the node enters the scene tree for the first time.

    private VBoxContainer _menuInicial;
    private VBoxContainer _menuOpcoes;  
    private HSlider _sliderSom;

    private Control _painelSom;
    private Control _painelIluminacao;
    private HSlider _sliderIluminacao;
	public override void _Ready()
    {
        // Garante que o mouse estará visível quando o menu abrir
        Input.MouseMode = Input.MouseModeEnum.Visible;

        _menuInicial = GetNode<VBoxContainer>("MenuInicial");
        _menuOpcoes = GetNode<VBoxContainer>("MenuOpcoes");
        _sliderSom = GetNode<HSlider>("MenuOpcoes/SliderSom");

        int masterBusIndex = AudioServer.GetBusIndex("Master");
        float volumeDb = AudioServer.GetBusVolumeDb(masterBusIndex);
        _sliderSom.Value = Mathf.DbToLinear(volumeDb);

        _menuInicial.Show();
        _menuOpcoes.Hide();
    }

     // Função para o botão JOGAR
    public void OnJogarPressed()
    {      
       GetTree().ChangeSceneToFile(CenaDoJogo);        
    }

    //---- Functions for the OPTIONS button ----
    public void OnOpcoesPressed()
    {
        _menuInicial.Hide();
        _menuOpcoes.Show();
    }    
    // Function for the BACK button in the options menu
    public void OnVoltarPressed()
    {
        _menuOpcoes.Hide();
        _menuInicial.Show();
    }

    public void OnSliderSomValueChanged(float valorLinear)
    {
        int masterBusIndex = AudioServer.GetBusIndex("Master");
        float valorEmDb = Mathf.LinearToDb(valorLinear);
        AudioServer.SetBusVolumeDb(masterBusIndex, valorEmDb);
        AudioServer.SetBusMute(masterBusIndex, valorLinear == 0);
    }

    // Função para o botão SAIR
    public void OnSairPressed()
    {
        GetTree().Quit();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}