using AppGallery.Models;
using AppGallery.Views.Cells;
using AppGallery.Views.Components.Forms;
using AppGallery.Views.Components.Mains;
using AppGallery.Views.Layouts;
using AppGallery.Views.Lists;
using AppGallery.Views.Visuals;

namespace AppGallery.Repositories;

internal class CategoryRepository
{
    public static List<Category> GetCategories()
    {
        List<Category> categories =
        [
            new()
            {
                Name = "Layout",
                Components =
                [
                    new Component
                    {
                        Title = "StackLayout",
                        Description = "Organização sequencial dos elementos",
                        Page = typeof(StackLayoutPage)
                    },
                    new Component
                    {
                        Title = "FlexLayoutPage",
                        Description = "Organização flex dos elementos",
                        Page = typeof(FlexLayoutPage)
                    }
                ]
            },

            new()
            {
                Name = "Components (Views)",
                Components =
                [
                    new Component
                    {
                        Title = "BoxView",
                        Description = "Um componente que cria uma caixa para ser apresentada",
                        Page = typeof(BoxViewPage)
                    },
                    new Component
                    {
                        Title = "Label", Description = "Apresenta um determinado texto", Page = typeof(LabelPage)
                    },
                    new Component
                    {
                        Title = "Button",
                        Description = "Apresenta customizações para botões",
                        Page = typeof(ButtonPage)
                    },
                    new Component
                    {
                        Title = "Image",
                        Description = "Apresenta disposição de imagem na tela",
                        Page = typeof(ImagePage)
                    },
                    new Component
                    {
                        Title = "ImageButton",
                        Description = "Apresenta um botão dem forma de imagem",
                        Page = typeof(ImageButtonPage)
                    }
                ]
            },
            new()
            {
                Name = "Visuais",
                Components =
                [
                    new Component
                    {
                        Title = "Frame",
                        Description = "Caixa que envolve outros elementos",
                        Page = typeof(FramePage)
                    },
                    new Component
                    {
                        Title = "Border",
                        Description = "Caixa que envolve outros elementos",
                        Page = typeof(BorderPage)
                    },
                    new Component
                    {
                        Title = "Shadow", Description = "Adiciona sombra em componentes", Page = typeof(ShadowPage)
                    }
                ]
            },
            new()
            {
                Name = "Formulários",
                Components =
                [
                    new Component
                    {
                        Title = "Entry",
                        Description = "Cria uma caixa para entrada de textos",
                        Page = typeof(EntryPage)
                    },
                    new Component
                    {
                        Title = "Edit",
                        Description = "Cria uma caixa para entrada de textos e quebra de linhas",
                        Page = typeof(EditPage)
                    },
                    new Component
                    {
                        Title = "CheckBox",
                        Description = "Cria um checkbox para seleção",
                        Page = typeof(CheckBoxPage)
                    },
                    new Component
                    {
                        Title = "RadioButton",
                        Description = "Cria uma caixa de marcação de escolha única",
                        Page = typeof(RadioButtonPage)
                    },
                    new Component
                    {
                        Title = "Switch",
                        Description = "Altera um determinado estado para ligado ou desligado",
                        Page = typeof(SwitchPage)
                    },
                    new Component
                    {
                        Title = "Stepper",
                        Description = "Cria opções de incrementar ou decrementar um valor numérico",
                        Page = typeof(StepperPage)
                    },
                    new Component
                    {
                        Title = "Slide",
                        Description = "Informa um valor de acordo com o ponto ao qual foi deslizado",
                        Page = typeof(SlidePage)
                    },
                    new Component
                    {
                        Title = "Timepicker",
                        Description = "Disponibiliza hora, minuto,...",
                        Page = typeof(TimePickerPage)
                    },
                    new Component
                    {
                        Title = "DatePicker", Description = "Disponibiliza data", Page = typeof(DatePickerPage)
                    },
                    new Component
                    {
                        Title = "Searchbar",
                        Description = "Disponibiliza um controle para pesquisa",
                        Page = typeof(SearchbarPage)
                    },
                    new Component
                    {
                        Title = "Picker",
                        Description = "Selecionar um determinado item da lista",
                        Page = typeof(PickerPage)
                    }
                ]
            },
            new()
            {
                Name = "Células",
                Components =
                [
                    new Component
                    {
                        Title = "TextCell",
                        Description =
                            "Apresenta até duas labels onde uma é destinada ao título e outra a descrição",
                        Page = typeof(TextCellPage)
                    },
                    new Component
                    {
                        Title = "ImageCell",
                        Description =
                            "Apresenta uma imagem com duas labels, uma destinada ao título e a outra a descrição",
                        Page = typeof(ImageCellPage)
                    },
                    new Component
                    {
                        Title = "SwitchCell",
                        Description =
                            "Apresenta label em conjunto com um switch",
                        Page = typeof(SwitchCellPage)
                    }
                ]
            },
            new()
            {
                Name = "Listas e Coleções",
                Components =
                [
                    new Component
                    {
                        Title = "Picker",
                        Description = "Apresenta um lista de itens para selecionar",
                        Page = typeof(PickerListPage)
                    },
                    new Component
                    {
                        Title = "ListView",
                        Description = "Apresenta uma lista de itens",
                        Page = typeof(ListViewPage)
                    },
                    new Component
                    {
                        Title = "CollectionView",
                        Description = "Apresenta uma coleção de itens",
                        Page = typeof(CollectionViewPage)
                    },
                    new Component
                    {
                        Title = "CarouselView",
                        Description = "Apresenta uma lista de itens horizontais com navegação lateral.",
                        Page = typeof(CarouselViewPage)
                    },
                    new Component
                    {
                        Title = "BindableLayout (Attribute)",
                        Description = "Permite que os layouts apresentem nossas listas e coleções.",
                        Page = typeof(BindableLayoutPage)
                    },
                    new Component
                    {
                        Title = "DataTemplateSelector (Class)",
                        Description = "Permite que os itens possam ser apresentados com layouts diferentes.",
                        Page = typeof(DataTemplateSelectorPage)
                    }

                ],
            }
        ];

        return categories;
    }
}